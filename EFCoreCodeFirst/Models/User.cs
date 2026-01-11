namespace EFCoreCodeFirst.Models
{
    public class User
    {
        public int Id { get; set; } // первинний ключ
        public string Name { get; set; } = null!; // інші поля
        public int Age { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // !!! додаємо колекцію замовлень
        public List<Order> Orders { get; set; } = new();
    }
}