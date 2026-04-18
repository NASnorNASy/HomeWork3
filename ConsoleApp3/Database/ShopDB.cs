using ConsoleApp3.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3.Database
{
    internal class ShopDB : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=ShopDB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Електроніка" },
                new Category { Id = 2, Name = "Одяг" },
                new Category { Id = 3, Name = "Дім та сад" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Смартфон", Price = 15000, CategoryId = 1 },
                new Product { Id = 2, Name = "Ноутбук", Price = 35000, CategoryId = 1 },
                new Product { Id = 3, Name = "Навушники", Price = 2500, CategoryId = 1 },
                new Product { Id = 4, Name = "Футболка", Price = 600, CategoryId = 2 },
                new Product { Id = 5, Name = "Джинси", Price = 1200, CategoryId = 2 },
                new Product { Id = 6, Name = "Худі", Price = 1800, CategoryId = 2 },
                new Product { Id = 7, Name = "Лампа настільна", Price = 850, CategoryId = 3 },
                new Product { Id = 8, Name = "Набір посуду", Price = 3200, CategoryId = 3 }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order { Id = 1, OrderDate = new DateTime(2026, 4, 15), CustomerName = "Руслана" },
                new Order { Id = 2, OrderDate = new DateTime(2026, 4, 16), CustomerName = "Олександр" },
                new Order { Id = 3, OrderDate = new DateTime(2026, 4, 17), CustomerName = "Марія" }
            );

            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem { Id = 1, OrderId = 1, ProductId = 1, Quantity = 1 },
                new OrderItem { Id = 2, OrderId = 1, ProductId = 4, Quantity = 2 },
                new OrderItem { Id = 3, OrderId = 2, ProductId = 2, Quantity = 1 },
                new OrderItem { Id = 4, OrderId = 2, ProductId = 3, Quantity = 1 },
                new OrderItem { Id = 5, OrderId = 3, ProductId = 8, Quantity = 1 },
                new OrderItem { Id = 6, OrderId = 3, ProductId = 7, Quantity = 3 }
            );
        }
    }
}
