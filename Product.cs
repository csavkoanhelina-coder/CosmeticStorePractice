using System;
using System.Collections.Generic;
using System.Text;

namespace CosmeticStorePractice
{
    /// <summary>
    /// Описує товар магазину косметики.
    /// Містить основну інформацію про товар, ціну, кількість та гарантію.
    /// </summary>
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Brand { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public double Price { get; set; }

        public int Quantity { get; set; }

        public int WarrantyMonths { get; set; }
    }
}
