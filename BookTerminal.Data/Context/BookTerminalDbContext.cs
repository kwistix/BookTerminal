using BookTerminal.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BookTerminal.Data.Context
{
    /// <summary>
    /// Контекст базы данных информационной системы терминала.
    /// </summary>
    public class BookTerminalDbContext : DbContext
    {
        /// <summary>
        /// Инициализирует новый экземпляр контекста с заданными параметрами.
        /// </summary>
        /// <param name="options">Параметры подключения к базе данных.</param>
        public BookTerminalDbContext(DbContextOptions<BookTerminalDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Unit> Units => Set<Unit>();
        public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductAuthor> ProductAuthors => Set<ProductAuthor>();
        public DbSet<OrderStatus> OrderStatuses => Set<OrderStatus>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        /// <summary>
        /// Настраивает составные ключи и связи сущностей.
        /// </summary>
        /// <param name="modelBuilder">Построитель модели EF Core.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductAuthor>()
                .HasKey(pa => new { pa.Article, pa.AuthorId });

            modelBuilder.Entity<ProductAuthor>()
                .HasOne(pa => pa.Product)
                .WithMany(p => p.ProductAuthors)
                .HasForeignKey(pa => pa.Article);

            modelBuilder.Entity<ProductAuthor>()
                .HasOne(pa => pa.Author)
                .WithMany(a => a.ProductAuthors)
                .HasForeignKey(pa => pa.AuthorId);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Status)
                .WithMany(s => s.Orders)
                .HasForeignKey(o => o.StatusId);
        }
    }
}
