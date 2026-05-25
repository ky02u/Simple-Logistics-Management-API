using LogisticsManagementAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics;

namespace LogisticsManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InventoryController : ControllerBase
    {
        private readonly LogisticsManagementContext _context;
        private readonly IMemoryCache _cache;

        public InventoryController(
            LogisticsManagementContext context,
            IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        // GET
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventoryItem>>> GetInventory()
        {
            var stopwatch = Stopwatch.StartNew();

            const string cacheKey = "inventoryList";

            if (!_cache.TryGetValue(cacheKey, out List<InventoryItem>? items))
            {
                items = await _context.InventoryItems
                    .AsNoTracking()
                    .ToListAsync();

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

                _cache.Set(cacheKey, items, cacheOptions);
            }

            stopwatch.Stop();

            Console.WriteLine(
                $"Inventory request completed in {stopwatch.ElapsedMilliseconds} ms");

            return Ok(items);
        }

        // GET
        [HttpGet("{id}")]
        public async Task<ActionResult<InventoryItem>> GetInventoryItem(int id)
        {
            var item = await _context.InventoryItems
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.ItemId == id);

            if (item == null)
            {
                return NotFound($"Inventory item with ID {id} not found.");
            }

            return Ok(item);
        }

        // POST
        [HttpPost]
        public async Task<ActionResult<InventoryItem>> AddInventoryItem(
            InventoryItem item)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.InventoryItems.Add(item);

            await _context.SaveChangesAsync();

            _cache.Remove("inventoryList");

            return CreatedAtAction(
                nameof(GetInventoryItem),
                new { id = item.ItemId },
                item);
        }

        // DELETE
        [Authorize(Roles = "Manager")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInventoryItem(int id)
        {
            var item = await _context.InventoryItems.FindAsync(id);

            if (item == null)
            {
                return NotFound(
                    $"Inventory item with ID {id} not found.");
            }

            _context.InventoryItems.Remove(item);

            await _context.SaveChangesAsync();

            _cache.Remove("inventoryList");

            return NoContent();
        }
    }
}