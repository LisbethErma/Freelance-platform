using System.Data.Entity;
using FreelancePlatform.DAL.Entities;

namespace FreelancePlatform.DAL
{
    public class FreelancePlatformDbContext : DbContext
    {
        public FreelancePlatformDbContext()
            : base("name=FreelancePlatformConnection")
        {
            // Отключаем всё для чистого старта
            Configuration.ProxyCreationEnabled = false;
            Configuration.LazyLoadingEnabled = false;
            Configuration.AutoDetectChangesEnabled = false;

            // Отключаем любую инициализацию
            Database.SetInitializer<FreelancePlatformDbContext>(null);

            // Включаем логирование SQL
            Database.Log = sql => System.Diagnostics.Debug.WriteLine($"SQL: {sql}");
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Application> Applications { get; set; }

        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("public");

            // УПРОЩЕННАЯ конфигурация - используем существующие свойства

            // Order -> Customer
            modelBuilder.Entity<Order>()
                .HasRequired(o => o.Customer)
                .WithMany(u => u.OrdersAsCustomer)  // Используем существующее свойство
                .HasForeignKey(o => o.CustomerId)
                .WillCascadeOnDelete(false);

            // Order -> Freelancer (опционально)
            modelBuilder.Entity<Order>()
                .HasOptional(o => o.Freelancer)
                .WithMany(u => u.OrdersAsFreelancer)  // Используем существующее свойство
                .HasForeignKey(o => o.FreelancerId)
                .WillCascadeOnDelete(false);

            // Application -> Order
            modelBuilder.Entity<Application>()
                .HasRequired(a => a.Order)
                .WithMany()  // Без навигационного свойства
                .HasForeignKey(a => a.OrderId)
                .WillCascadeOnDelete(false);

            // Application -> Freelancer
            modelBuilder.Entity<Application>()
                .HasRequired(a => a.Freelancer)
                .WithMany()  // Без навигационного свойства
                .HasForeignKey(a => a.FreelancerId)
                .WillCascadeOnDelete(false);

            // Убедимся, что EF не создает лишних столбцов
            modelBuilder.Entity<Order>().ToTable("orders");
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<Application>().ToTable("applications");
        }
    }
}