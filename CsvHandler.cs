using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace CosmeticStorePractice
{
    public static class CsvHandler
    {
        /// <summary>
        /// Завантажує список товарів з CSV-файлу "products.csv".
        /// </summary>
        public static List<Product> LoadProducts()
        {
            var list = new List<Product>();
            if (!File.Exists("products.csv"))
            {
                return list;
            }

            foreach (string line in File.ReadAllLines("products.csv"))
            {
                string[] parts = line.Split(';');
                if (parts.Length != 7)
                {
                    continue;
                }

                list.Add(new Product
                {
                    Id = int.Parse(parts[0]),
                    Name = parts[1],
                    Brand = parts[2],
                    Category = parts[3],
                    Price = double.Parse(parts[4]),
                    Quantity = int.Parse(parts[5]),
                    WarrantyMonths = int.Parse(parts[6])
                });
            }

            return list;
        }

        /// <summary>
        /// Зберігає список товарів у CSV-файл "products.csv".
        /// </summary>
        public static void SaveProducts(List<Product> products)
        {
            List<string> lines = new List<string>();
            foreach (Product p in products)
            {
                lines.Add($"{p.Id};{p.Name};{p.Brand};{p.Category};{p.Price};{p.Quantity};{p.WarrantyMonths}");
            }

            File.WriteAllLines("products.csv", lines);
        }

        /// <summary>
        /// Завантажує список користувачів з CSV-файлу "users.csv".
        /// </summary>
        public static List<User> LoadUsers()
        {
            var list = new List<User>();
            if (!File.Exists("users.csv"))
            {
                return list;
            }

            foreach (string line in File.ReadAllLines("users.csv"))
            {
                string[] parts = line.Split(';');
                if (parts.Length != 4)
                {
                    continue;
                }

                list.Add(new User
                {
                    Id = int.Parse(parts[0]),
                    Email = parts[1],
                    Password = parts[2],
                    Role = parts[3]
                });
            }

            return list;
        }

        /// <summary>
        /// Зберігає список користувачів у CSV-файл "users.csv".
        /// </summary>
        public static void SaveUsers(List<User> users)
        {
            List<string> lines = new List<string>();
            foreach (User u in users)
            {
                lines.Add($"{u.Id};{u.Email};{u.Password};{u.Role}");
            }

            File.WriteAllLines("users.csv", lines);
        }

        /// <summary>
        /// Завантажує список продажів (чеків) з CSV-файлу "sales.csv".
        /// </summary>
        public static List<Sale> LoadSales()
        {
            var list = new List<Sale>();
            if (!File.Exists("sales.csv"))
            {
                return list;
            }

            foreach (string line in File.ReadAllLines("sales.csv"))
            {
                string[] parts = line.Split(';');
                if (parts.Length != 4)
                {
                    continue;
                }

                list.Add(new Sale
                {
                    Id = int.Parse(parts[0]),
                    ProductId = int.Parse(parts[1]),
                    Quantity = int.Parse(parts[2]),
                    WarrantyEnd = DateTime.Parse(parts[3])
                });
            }

            return list;
        }

        /// <summary>
        /// Зберігає список продажів (чеків) у CSV-файл "sales.csv".
        /// </summary>
        public static void SaveSales(List<Sale> sales)
        {
            List<string> lines = new List<string>();
            foreach (Sale s in sales)
            {
                lines.Add($"{s.Id};{s.ProductId};{s.Quantity};{s.WarrantyEnd:yyyy-MM-dd}");
            }

            File.WriteAllLines("sales.csv", lines);
        }

        /// <summary>
        /// Створює хеш пароля за допомогою алгоритму SHA-256.
        /// </summary>
        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
