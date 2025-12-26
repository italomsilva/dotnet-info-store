using Microsoft.EntityFrameworkCore;
using Api.model;

namespace Api.data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Relacionamento 1->1 (1 Pedido ---> 1 Rastreamento)
            modelBuilder.Entity<OrderModel>()
                .HasOne(order => order.Tracking)
                .WithOne(track => track.Order)
                .HasForeignKey<TrackingModel>(track => track.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relacionamento 1->n (1 Cliente ---> n Pedidos)
            modelBuilder.Entity<CustomerModel>()
                .HasMany(cust => cust.Orders)
                .WithOne(order => order.Customer)
                .HasForeignKey(order => order.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);


            // Relacionamento n->n (n Produtos ---> n Pedidos)
            modelBuilder.Entity<OrderItemModel>()
                .HasKey(oi => new { oi.OrderId, oi.ProductId });

            modelBuilder.Entity<OrderItemModel>()
                .HasOne(oi => oi.Order)
                .WithMany(order => order.Products)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItemModel>()
                .HasOne(oi => oi.Product)
                .WithMany() // aqui ficou vazio pois não preciso de lista de orderItem nos products
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);


        }

        public DbSet<CustomerModel> Customers { get; set; }
        public DbSet<OrderModel> Orders { get; set; }
        public DbSet<ProductModel> Products { get; set; }
        public DbSet<TrackingModel> Trackings { get; set; }
        public DbSet<OrderItemModel> OrderItems { get; set; }
    }
}