using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ShoesWPF.Models;

namespace ShoesWPF
{
    public class DatabaseContext : DbContext
    {
        public DbSet<Category> Categories { get; set;  }
        public DbSet<DeliveryPoint> DeliveryPoints { get; set; }
        public DbSet<Manufacture> Manufactures { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseMySQL(@"server=127.0.0.1;uid=root;pwd=secret;database=shoesdb");
    }
}
