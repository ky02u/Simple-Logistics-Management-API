using System.ComponentModel.DataAnnotations;

namespace LogisticsManagementAPI.Models
{
    public class InventoryItem
    {
        [Key]
        public int ItemId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public int Quantity { get; set; }

        [Required]
        public string Location { get; set; } = string.Empty;

        // Foreign Key
        public int? OrderId { get; set; }

        // Navigation Property
        public Order? Order { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine($"Item: {Name} | Quantity: {Quantity} | Location: {Location}");
        }
    }
}