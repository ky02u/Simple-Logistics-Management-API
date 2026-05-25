using System.ComponentModel.DataAnnotations;

namespace LogisticsManagementAPI.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        public DateTime DatePlaced { get; set; }

           public string SessionId { get; set; } = Guid.NewGuid().ToString();

        public List<InventoryItem> Items { get; set; } = new();

        public void AddItem(InventoryItem item)
        {
            if (item != null)
            {
                Items.Add(item);
            }
        }

        public void RemoveItem(int itemId)
        {
            var item = Items.FirstOrDefault(i => i.ItemId == itemId);

            if (item != null)
            {
                Items.Remove(item);
            }
        }

        public string GetOrderSummary()
        {
            return $"Order #{OrderId} for {CustomerName} | Items: {Items.Count} | Placed: {DatePlaced.ToShortDateString()}";
        }
    }
}