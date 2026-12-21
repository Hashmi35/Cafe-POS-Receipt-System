using System;


namespace Cafe_POS___Receipt_System.Models
{
    public class MenuItem
    {
        public int Id { get; set; }
        public string ItemName { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }

        // Makes ComboBox automatically display: "Iced Latte ($2.50)"
        public override string ToString()
        {
            return $"{ItemName} (${Price:F2})";
        }
    }

    public class OrderItem
    {
        public string ItemName { get; set; } = "";
        public int Qty { get; set; }
        public decimal UnitPrice { get; set; }

        // Automatically calculates Qty * UnitPrice whenever Qty changes
        public decimal LineTotal => Qty * UnitPrice;
    }
}