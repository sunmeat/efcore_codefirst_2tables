using EFCoreCodeFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreCodeFirst
{
    // окремий клас для CRUD операцій
    public class DatabaseOperations
    {
        private readonly AppDbContext _context;

        public DatabaseOperations(AppDbContext context)
        {
            _context = context;
        }

        // === CRUD для User ====================================================

        public async Task AddUser(string name, int age)
        {
            var user = new User { Name = name, Age = age };
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            Console.WriteLine($"Користувача '{name}' додано з ID: {user.Id}");
        }

        public async Task GetAllUsers()
        {
            var users = await _context.Users.Include(u => u.Orders).ToListAsync();
            Console.WriteLine("\n=== Список користувачів ===");
            foreach (var user in users)
            {
                Console.WriteLine($"ID: {user.Id}, Ім'я: {user.Name}, Вік: {user.Age}, Замовлень: {user.Orders.Count}");
            }
        }

        public async Task<User?> GetUserById(int id)
        {
            return await _context.Users.Include(u => u.Orders).FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task UpdateUser(int id, string? newName = null, int? newAge = null)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                if (newName != null) user.Name = newName;
                if (newAge != null) user.Age = newAge.Value;
                await _context.SaveChangesAsync();
                Console.WriteLine($"Користувача ID {id} оновлено");
            }
            else
            {
                Console.WriteLine($"Користувача з ID {id} не знайдено");
            }
        }

        public async Task DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                Console.WriteLine($"Користувача ID {id} видалено");
            }
            else
            {
                Console.WriteLine($"Користувача з ID {id} не знайдено");
            }
        }

        // === CRUD для Order =========================================================

        public async Task AddOrder(int userId, string productName, decimal price)
        {
            var order = new Order
            {
                UserId = userId,
                ProductName = productName,
                Price = price
            };
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            Console.WriteLine($"Замовлення '{productName}' додано з ID: {order.Id}");
        }

        public async Task GetAllOrders()
        {
            var orders = await _context.Orders.Include(o => o.User).ToListAsync();
            Console.WriteLine("\n=== Список замовлень ===");
            foreach (var order in orders)
            {
                Console.WriteLine($"ID: {order.Id}, Продукт: {order.ProductName}, Ціна: {order.Price:C}, Користувач: {order.User?.Name}");
            }
        }

        public async Task GetOrdersByUserId(int userId)
        {
            var orders = await _context.Orders.Where(o => o.UserId == userId).ToListAsync();
            Console.WriteLine($"\n=== Замовлення користувача ID {userId} ===");
            foreach (var order in orders)
            {
                Console.WriteLine($"ID: {order.Id}, Продукт: {order.ProductName}, Ціна: {order.Price:C}");
            }
        }

        public async Task UpdateOrder(int id, string? newProductName = null, decimal? newPrice = null)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                if (newProductName != null) order.ProductName = newProductName;
                if (newPrice != null) order.Price = newPrice.Value;
                await _context.SaveChangesAsync();
                Console.WriteLine($"Замовлення ID {id} оновлено");
            }
            else
            {
                Console.WriteLine($"Замовлення з ID {id} не знайдено");
            }
        }

        public async Task DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                Console.WriteLine($"Замовлення ID {id} видалено");
            }
            else
            {
                Console.WriteLine($"Замовлення з ID {id} не знайдено");
            }
        }
    }

    /////////////////////////////////////////////////////////////////////////////

    class Program
    {
        static async Task Main()
        {
            Console.Title = "Code First: 2 таблиці";
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            await using (var context = new AppDbContext())
            {
                
                await context.Database.EnsureDeletedAsync(); // видалення існуючої БД
                await context.Database.EnsureCreatedAsync(); // створення БД, якщо її не існує

                var db = new DatabaseOperations(context);

                // демо CRUD операцій
                Console.WriteLine("=== ДЕМОНСТРАЦІЯ CRUD ОПЕРАЦІЙ ===\n");

                // CREATE - додавання користувачів
                Console.WriteLine("--- CREATE: Додавання користувачів ---");
                await db.AddUser("Іван Петренко", 25);
                await db.AddUser("Марія Коваленко", 30);
                await db.AddUser("Олег Шевченко", 22);

                // READ - перегляд всіх користувачів
                await db.GetAllUsers();

                // CREATE - додавання замовлень
                Console.WriteLine("\n--- CREATE: Додавання замовлень ---");
                await db.AddOrder(1, "Ноутбук", 25000);
                await db.AddOrder(1, "Мишка", 500);
                await db.AddOrder(2, "Клавіатура", 1500);
                await db.AddOrder(3, "Монітор", 8000);

                // READ - перегляд всіх замовлень
                await db.GetAllOrders();

                // READ - замовлення конкретного користувача
                await db.GetOrdersByUserId(1);

                // UPDATE - оновлення користувача
                Console.WriteLine("\n--- UPDATE: Оновлення даних ---");
                await db.UpdateUser(1, newAge: 26);
                await db.UpdateOrder(1, newPrice: 24000);

                // перегляд після оновлення
                await db.GetAllUsers();
                await db.GetAllOrders();

                // DELETE - видалення замовлення
                Console.WriteLine("\n--- DELETE: Видалення ---");
                await db.DeleteOrder(2);
                await db.GetAllOrders();

                // видалення користувача (каскадно видаляє всі його замовлення)
                Console.WriteLine("\n--- DELETE: Видалення користувача (каскадне видалення замовлень) ---");
                await db.DeleteUser(1);
                await db.GetAllUsers();
                await db.GetAllOrders();
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}