using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockManagement1MVC.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CurrentPrice { get; set; }

        // Navigation
        public List<StockEntry> StockEntries { get; set; } = new();

        // Stock calculé (pas stocké en DB)
        [NotMapped]
        public int CurrentStock
        {
            get
            {
                if (StockEntries == null) return 0;

                int total = 0;

                foreach (var se in StockEntries)
                {
                    if (se.StockOperation == StockOperation.Entry)
                        total += se.Quantity;
                    else if (se.StockOperation == StockOperation.Exit)
                        total -= se.Quantity;
                }

                return total;
            }
        }
    }
}