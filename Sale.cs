using System;
using System.Collections.Generic;
using System.Text;

namespace CosmeticStorePractice
{
    /// <summary>
    /// Описує інформацію про продаж товару.
    /// Використовується для зберігання даних чеку.
    /// </summary>
    public class Sale
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public DateTime WarrantyEnd { get; set; }
    }
}
