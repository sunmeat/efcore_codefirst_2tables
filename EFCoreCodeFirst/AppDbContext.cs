using EFCoreCodeFirst.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EFCoreCodeFirst
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Order> Orders => Set<Order>();

        public AppDbContext()
        {

        }

        // цей метод викликається автоматично
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .Build();

                optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // налаштування для User (як було)
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Age).IsRequired().HasDefaultValue(18);
            });

            // налаштування для Order + зв'язок !!!
            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Price).HasPrecision(18, 2);

                entity.HasOne(o => o.User)           // кожне замовлення має одного користувача
                      .WithMany(u => u.Orders)       // один користувач може мати багато замовлень
                      .HasForeignKey(o => o.UserId)  // зовнішній ключ
                      .OnDelete(DeleteBehavior.Cascade); // якщо видалити користувача — то й видалити його замовлення
            });
        }
    }
}