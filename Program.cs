using System;
using System.Collections.Generic;
using System.Text;

namespace CosmeticStorePractice
{
    public class Program
    {
        private static User? currentUser;

        /// <summary>
        /// Точка входу в програму. Налаштовує кодування консолі для роботи з UTF-8
        /// та викликає меню авторизації користувача.
        /// </summary>
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            AuthMenu();
        }

        /// <summary>
        /// Відображає меню авторизації користувача у консолі.
        /// Дозволяє увійти в систему, зареєструвати нового користувача або вийти з програми.
        /// Виконує перевірку правильності введення вибору користувача.
        /// </summary>
        private static void AuthMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("--------- Ласкаво просимо до магазину косметики! ---------");
                Console.ResetColor();
                Console.WriteLine("Будь ласка, увійдіть або зареєструйтеся, щоб продовжити.\n");

                Console.WriteLine("1. Увійти");
                Console.WriteLine("2. Зареєструватися");
                Console.WriteLine("0. Вихід");

                int choice;
                while (true)
                {
                    Console.Write("Ваш вибір (0-2): ");
                    string? input = Console.ReadLine();
                    if (int.TryParse(input, out choice) && choice >= 0 && choice <= 2)
                    {
                        break;
                    }

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Помилка: введіть число від 0 до 2!");
                    Console.ResetColor();
                }

                switch (choice)
                {
                    case 1:
                        Login();
                        if (currentUser != null)
                        {
                            MainMenu();
                        }

                        break;

                    case 2:
                        Register();
                        break;

                    case 0:
                        return;
                }
            }
        }

        /// <summary>
        /// Виконує авторизацію користувача за допомогою введеного email та пароля.
        /// Порівнює введені дані з даними користувачів, збереженими у CSV.
        /// </summary>
        private static void Login()
        {
            Console.Write("Email: ");
            string email = Console.ReadLine() ?? string.Empty;

            Console.Write("Пароль: ");
            string pass = Console.ReadLine() ?? string.Empty;

            string hash = CsvHandler.HashPassword(pass);
            List<User> users = CsvHandler.LoadUsers();

            currentUser = null;
            foreach (User user in users)
            {
                if (user.Email == email && user.Password == hash)
                {
                    currentUser = user;
                    break;
                }
            }

            if (currentUser == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Невірний логін або пароль!");
                Console.ResetColor();
                Pause();
            }
        }

        /// <summary>
        /// Виконує реєстрацію нового користувача.
        /// Перевіряє, чи користувач з таким email вже існує.
        /// Якщо ні — створює нового користувача з унікальним Id,
        /// зберігає його у CSV і повідомляє про успішну реєстрацію.
        private static void Register()
        {
            Console.Write("Email: ");
            string email = Console.ReadLine() ?? string.Empty;

            Console.Write("Пароль: ");
            string pass = Console.ReadLine() ?? string.Empty;

            List<User> users = CsvHandler.LoadUsers();

            bool userExists = false;
            foreach (User user in users)
            {
                if (user.Email == email)
                {
                    userExists = true;
                    break;
                }
            }

            if (userExists)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Користувач вже існує!");
                Console.ResetColor();
                Pause();
                return;
            }

            int newId = 1;
            if (users.Count > 0)
            {
                int maxId = users[0].Id;
                for (int i = 1; i < users.Count; i++)
                {
                    if (users[i].Id > maxId)
                    {
                        maxId = users[i].Id;
                    }
                }

                newId = maxId + 1;
            }

            users.Add(new User
            {
                Id = newId,
                Email = email,
                Password = CsvHandler.HashPassword(pass),
                Role = "User"
            });

            CsvHandler.SaveUsers(users);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Реєстрація успішна!");
            Console.ResetColor();
            Pause();
        }

        /// <summary>
        /// Відображає головне меню магазину косметики.
        /// Дозволяє користувачу переходити до каталогів товарів, продажів, управління товарами та аналітики.
        /// </summary>
        private static void MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"----- МАГАЗИН КОСМЕТИКИ -----");
                Console.ResetColor();

                Console.WriteLine("1. Каталог");
                Console.WriteLine("2. Продажі");
                Console.WriteLine("3. Управління товарами");
                Console.WriteLine("4. Аналітика");
                Console.WriteLine("0. Вихід");

                int choice;
                while (true)
                {
                    Console.Write("Ваш вибір (0-4): ");
                    string? input = Console.ReadLine();
                    if (int.TryParse(input, out choice) && choice >= 0 && choice <= 4)
                    {
                        break;
                    }

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Помилка: введіть число від 0 до 4!");
                    Console.ResetColor();
                }

                switch (choice)
                {
                    case 1:
                        CatalogMenu();
                        break;

                    case 2:
                        SalesMenu();
                        break;

                    case 3:
                        ManageMenu();
                        break;

                    case 4:
                        AnalyticsMenu();
                        break;

                    case 0:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Дякуємо за візит! До побачення!");
                        Console.ResetColor();
                        Pause();
                        return;
                }
            }
        }

        /// <summary>
        /// Відображає меню каталогу товарів магазину косметики.
        /// </summary>
        private static void CatalogMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("----- КАТАЛОГ ТОВАРІВ -----");
                Console.ResetColor();
                Console.WriteLine("1. Переглянути товари");
                Console.WriteLine("2. Пошук товару");
                Console.WriteLine("3. Сортування товарів");
                Console.WriteLine("0. Назад");

                int choice;
                while (true)
                {
                    Console.Write("Ваш вибір (0-3): ");
                    string? input = Console.ReadLine();
                    if (int.TryParse(input, out choice) && choice >= 0 && choice <= 3)
                    {
                        break;
                    }

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Помилка: введіть число від 0 до 3!");
                    Console.ResetColor();
                }

                List<Product> products = CsvHandler.LoadProducts();

                switch (choice)
                {
                    case 1:
                        ShowProducts(products);
                        Console.WriteLine("\nНатисніть будь-яку клавішу...");
                        Console.ReadKey();
                        break;

                    case 2:
                        Console.Write("Введіть назву: ");
                        string search = Console.ReadLine() ?? string.Empty;

                        if (string.IsNullOrWhiteSpace(search))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Помилка: пошуковий запит не може бути порожнім!");
                            Console.ResetColor();
                        }
                        else
                        {
                            List<Product> filteredProducts = new List<Product>();
                            foreach (Product product in products)
                            {
                                if (product.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                                {
                                    filteredProducts.Add(product);
                                }
                            }

                            if (filteredProducts.Count == 0)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine($"Товари за запитом '{search}' не знайдено!");
                                Console.ResetColor();
                            }
                            else
                            {
                                ShowProducts(filteredProducts);
                            }
                        }

                        Pause();
                        break;

                    case 3:
                        Console.WriteLine("1. За зростанням ціни");
                        Console.WriteLine("2. За спаданням ціни");
                        Console.WriteLine("0. Скасувати");

                        string? sort = Console.ReadLine();
                        if (sort == "1")
                        {
                            for (int i = 0; i < products.Count - 1; i++)
                            {
                                for (int j = 0; j < products.Count - 1 - i; j++)
                                {
                                    if (products[j].Price > products[j + 1].Price)
                                    {
                                        Product temp = products[j];
                                        products[j] = products[j + 1];
                                        products[j + 1] = temp;
                                    }
                                }
                            }

                            ShowProducts(products);
                        }
                        else if (sort == "2")
                        {
                            for (int i = 0; i < products.Count - 1; i++)
                            {
                                for (int j = 0; j < products.Count - 1 - i; j++)
                                {
                                    if (products[j].Price < products[j + 1].Price)
                                    {
                                        Product temp = products[j];
                                        products[j] = products[j + 1];
                                        products[j + 1] = temp;
                                    }
                                }
                            }

                            ShowProducts(products);
                        }
                        else if (sort != "0")
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Невірний вибір!");
                            Console.ResetColor();
                        }

                        Pause();
                        break;

                    case 0:
                        return;
                }
            }
        }

        /// <summary>
        /// Відображає меню продажів у магазині косметики.
        /// </summary>
        private static void SalesMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("----- ПРОДАЖІ -----");
                Console.ResetColor();
                Console.WriteLine("1. Купівля товару");
                Console.WriteLine("2. Перегляд чеків");
                Console.WriteLine("3. Перевірка гарантії");
                Console.WriteLine("0. Назад");

                int choice;
                while (true)
                {
                    Console.Write("Ваш вибір (0-3): ");
                    string? input = Console.ReadLine();
                    if (int.TryParse(input, out choice) && choice >= 0 && choice <= 3)
                    {
                        break;
                    }

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Помилка: введіть число від 0 до 3!");
                    Console.ResetColor();
                }

                switch (choice)
                {
                    case 1:
                        SaleProduct();
                        break;

                    case 2:
                        ShowSales(CsvHandler.LoadSales());
                        Pause();
                        break;

                    case 3:
                        CheckWarranty();
                        break;

                    case 0:
                        return;
                }
            }
        }

        /// <summary>
        /// Відображає меню управління товарами у магазині косметики.
        /// </summary>
        private static void ManageMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("----- УПРАВЛІННЯ ТОВАРАМИ -----");
                Console.ResetColor();
                Console.WriteLine("1. Додати товар");
                Console.WriteLine("2. Видалити товар");
                Console.WriteLine("3. Постачання товару");
                Console.WriteLine("0. Назад");

                int choice;
                while (true)
                {
                    Console.Write("Ваш вибір (0-3): ");
                    string? input = Console.ReadLine();
                    if (int.TryParse(input, out choice) && choice >= 0 && choice <= 3)
                    {
                        break;
                    }

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Помилка: введіть число від 0 до 3!");
                    Console.ResetColor();
                }

                List<Product> products = CsvHandler.LoadProducts();

                switch (choice)
                {
                    case 1:
                        AddProduct(products);
                        break;

                    case 2:
                        DeleteProduct(products);
                        break;

                    case 3:
                        SupplyProduct(products);
                        break;

                    case 0:
                        return;
                }
            }
        }

        /// <summary>
        /// Відображає меню аналітики товарів у магазині косметики.
        /// </summary>
        private static void AnalyticsMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("----- АНАЛІТИКА ТОВАРІВ -----");
                Console.ResetColor();
                Console.WriteLine("1. Найдорожчий товар");
                Console.WriteLine("2. Найдешевший товар");
                Console.WriteLine("3. Середня ціна");
                Console.WriteLine("0. Назад");

                int choice;
                while (true)
                {
                    Console.Write("Ваш вибір (0-3): ");
                    string? input = Console.ReadLine();
                    if (int.TryParse(input, out choice) && choice >= 0 && choice <= 3)
                    {
                        break;
                    }

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Помилка: введіть число від 0 до 3!");
                    Console.ResetColor();
                }

                List<Product> products = CsvHandler.LoadProducts();

                if (products.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Товарів немає!");
                    Console.ResetColor();
                    Pause();
                    return;
                }

                switch (choice)
                {
                    case 1:
                        Product max = products[0];
                        for (int i = 1; i < products.Count; i++)
                        {
                            if (products[i].Price > max.Price)
                            {
                                max = products[i];
                            }
                        }

                        Console.WriteLine($"Найдорожчий: {max.Name} - {max.Price} грн");
                        Pause();
                        break;

                    case 2:
                        Product min = products[0];
                        for (int i = 1; i < products.Count; i++)
                        {
                            if (products[i].Price < min.Price)
                            {
                                min = products[i];
                            }
                        }

                        Console.WriteLine($"Найдешевший: {min.Name} - {min.Price} грн");
                        Pause();
                        break;

                    case 3:
                        double sum = 0;
                        foreach (Product product in products)
                        {
                            sum += product.Price;
                        }

                        double avg = sum / products.Count;
                        Console.WriteLine($"Середня ціна: {avg:F2} грн");
                        Pause();
                        break;

                    case 0:
                        return;
                }
            }
        }

        /// <summary>
        /// Виконує процес продажу товару.
        /// </summary>
        private static void SaleProduct()
        {
            List<Product> products = CsvHandler.LoadProducts();

            if (products.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Наразі товарів немає в наявності!");
                Console.ResetColor();
                Pause();
                return;
            }

            ShowProducts(products);

            int id;
            while (true)
            {
                Console.Write("ID товару: ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out id) && id > 0)
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Помилка: введіть коректний ID (число більше 0)!");
                Console.ResetColor();
            }

            Product? product = null;
            foreach (Product p in products)
            {
                if (p.Id == id)
                {
                    product = p;
                    break;
                }
            }

            if (product == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Товар з ID {id} не знайдено!");
                Console.ResetColor();
                Pause();
                return;
            }

            int qty;
            while (true)
            {
                Console.Write($"Кількість (доступно {product.Quantity}): ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out qty) && qty > 0)
                {
                    if (qty <= product.Quantity)
                    {
                        break;
                    }

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Помилка: недостатньо товару! Доступно: {product.Quantity}");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Помилка: введіть коректну кількість (число більше 0)!");
                    Console.ResetColor();
                }
            }

            product.Quantity -= qty;
            CsvHandler.SaveProducts(products);

            List<Sale> sales = CsvHandler.LoadSales();

            int newId = 1;
            if (sales.Count > 0)
            {
                int maxId = sales[0].Id;
                for (int i = 1; i < sales.Count; i++)
                {
                    if (sales[i].Id > maxId)
                    {
                        maxId = sales[i].Id;
                    }
                }

                newId = maxId + 1;
            }

            Sale sale = new Sale
            {
                Id = newId,
                ProductId = product.Id,
                Quantity = qty,
                WarrantyEnd = DateTime.Today.AddMonths(product.WarrantyMonths)
            };

            sales.Add(sale);
            CsvHandler.SaveSales(sales);

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("========== ЧЕК ==========");
            Console.WriteLine($"Товар: {product.Name}");
            Console.WriteLine($"Ціна: {product.Price} грн");
            Console.WriteLine($"Кількість: {qty}");
            Console.WriteLine($"Сума: {product.Price * qty} грн");
            Console.WriteLine($"Гарантія до: {sale.WarrantyEnd:yyyy-MM-dd}");
            Console.WriteLine($"Номер чеку: {sale.Id}");
            Console.WriteLine("=========================");
            Console.WriteLine("Дякуємо за покупку!");
            Console.ResetColor();
            Pause();
        }

        /// <summary>
        /// Перевіряє стан гарантії товару за введеним ID чеку.
        /// </summary>
        private static void CheckWarranty()
        {
            int id;
            while (true)
            {
                Console.Write("ID чеку: ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out id) && id > 0)
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Помилка: введіть коректний ID (число більше 0)!");
                Console.ResetColor();
            }

            List<Sale> sales = CsvHandler.LoadSales();

            Sale? sale = null;
            foreach (Sale s in sales)
            {
                if (s.Id == id)
                {
                    sale = s;
                    break;
                }
            }

            if (sale == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Чек з ID {id} не знайдено!");
                Console.ResetColor();
                Pause();
                return;
            }

            string status = sale.WarrantyEnd >= DateTime.Today ? "АКТИВНА" : "ЗАКІНЧИЛАСЯ";
            ConsoleColor statusColor = sale.WarrantyEnd >= DateTime.Today ? ConsoleColor.Green : ConsoleColor.Red;

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Гарантія до {sale.WarrantyEnd:yyyy-MM-dd} — {status}");
            Console.ResetColor();
            Pause();
        }

        /// <summary>
        /// Відображає список товарів у консолі.
        /// Для кожного товару показує його ID, назву, ціну та кількість.
        /// Якщо список порожній, виводить повідомлення про відсутність товарів.
        /// </summary>
        private static void ShowProducts(List<Product> products)
        {
            if (products.Count == 0)
            {
                Console.WriteLine("Товарів не знайдено");
                return;
            }

            Console.WriteLine("ID  Назва                   Ціна    К-сть");
            Console.WriteLine("------------------------------------------");
            foreach (Product p in products)
            {
                Console.WriteLine($"{p.Id,-3} {p.Name,-23} {p.Price,-6} {p.Quantity}");
            }
        }

        /// <summary>
        /// Відображає список продажів (чеків) у консолі.
        /// </summary>
        private static void ShowSales(List<Sale> sales)
        {
            if (sales.Count == 0)
            {
                Console.WriteLine("Продажів немає");
                return;
            }

            Console.WriteLine("№   Товар ID  К-сть  Гарантія до");
            Console.WriteLine("--------------------------------");
            foreach (Sale s in sales)
            {
                Console.WriteLine($"{s.Id,-3} {s.ProductId,-8} {s.Quantity,-6} {s.WarrantyEnd:yyyy-MM-dd}");
            }
        }

        /// <summary>
        /// Додає новий товар до списку продуктів.
        /// </summary>
        private static void AddProduct(List<Product> products)
        {
            Console.Write("Назва: ");
            string name = Console.ReadLine() ?? string.Empty;

            Console.Write("Бренд: ");
            string brand = Console.ReadLine() ?? string.Empty;

            Console.Write("Категорія: ");
            string cat = Console.ReadLine() ?? string.Empty;

            double price;
            while (true)
            {
                Console.Write("Ціна: ");
                string? input = Console.ReadLine();
                if (double.TryParse(input, out price) && price > 0)
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Помилка: введіть коректну ціну (число більше 0)!");
                Console.ResetColor();
            }

            int warranty;
            while (true)
            {
                Console.Write("Гарантія (місяців, 0-60): ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out warranty) && warranty >= 0 && warranty <= 60)
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Помилка: введіть коректну гарантію (0-60 місяців)!");
                Console.ResetColor();
            }

            int newId = 1;
            if (products.Count > 0)
            {
                int maxId = products[0].Id;
                for (int i = 1; i < products.Count; i++)
                {
                    if (products[i].Id > maxId)
                    {
                        maxId = products[i].Id;
                    }
                }

                newId = maxId + 1;
            }

            products.Add(new Product
            {
                Id = newId,
                Name = name,
                Brand = brand,
                Category = cat,
                Price = price,
                Quantity = 10,
                WarrantyMonths = warranty
            });

            CsvHandler.SaveProducts(products);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Товар '{name}' успішно додано!");
            Console.ResetColor();
            Pause();
        }

        /// <summary>
        /// Видаляє товар зі списку продуктів за введеним ID.
        /// </summary>
        private static void DeleteProduct(List<Product> products)
        {
            int id;
            while (true)
            {
                Console.Write("ID товару: ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out id) && id > 0)
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Помилка: введіть коректний ID (число більше 0)!");
                Console.ResetColor();
            }

            int indexToRemove = -1;
            string? productName = null;

            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Id == id)
                {
                    indexToRemove = i;
                    productName = products[i].Name;
                    break;
                }
            }

            if (indexToRemove != -1 && productName != null)
            {
                Console.Write($"Видалити товар '{productName}'? (так/ні): ");
                string confirm = Console.ReadLine()?.ToLower() ?? string.Empty;

                if (confirm == "так" || confirm == "yes" || confirm == "т" || confirm == "y")
                {
                    products.RemoveAt(indexToRemove);
                    CsvHandler.SaveProducts(products);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Товар '{productName}' успішно видалено!");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("Видалення скасовано");
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Товар з ID {id} не знайдено!");
                Console.ResetColor();
            }

            Pause();
        }

        /// <summary>
        /// Додає вказану кількість товару до існуючого запасу.
        /// </summary>
        private static void SupplyProduct(List<Product> products)
        {
            int id;
            while (true)
            {
                Console.Write("ID товару: ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out id) && id > 0)
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Помилка: введіть коректний ID (число більше 0)!");
                Console.ResetColor();
            }

            Product? product = null;
            foreach (Product p in products)
            {
                if (p.Id == id)
                {
                    product = p;
                    break;
                }
            }

            if (product == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Товар з ID {id} не знайдено!");
                Console.ResetColor();
                Pause();
                return;
            }

            Console.WriteLine($"Поточний запас: {product.Quantity}");

            int qty;
            while (true)
            {
                Console.Write("Кількість для додавання: ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out qty) && qty > 0)
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Помилка: введіть коректну кількість (число більше 0)!");
                Console.ResetColor();
            }

            product.Quantity += qty;
            CsvHandler.SaveProducts(products);

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Постачання виконано! Новий запас: {product.Quantity}");
            Console.ResetColor();
            Pause();
        }

        /// <summary>
        /// Зупиняє виконання програми і чекає натискання будь-якої клавіші користувачем.
        /// Використовується для пауз між виведенням інформації на консоль.
        /// </summary>
        private static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey();
        }
    }
}
