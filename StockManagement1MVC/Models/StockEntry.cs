using System;

namespace StockManagement1MVC.Models
{
    public class StockEntry
    {
        public int StockEntryId { get; set; }

        public DateTime EntryDate { get; set; } = DateTime.Now;

        public StockOperation StockOperation { get; set; } // ✅ enum au lieu de int

        public int Quantity { get; set; } // ✅ quantité

        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}