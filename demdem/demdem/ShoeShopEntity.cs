using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace demdem
{
    public partial class ShoeShopEntity : DbContext
    {
        public ShoeShopEntity()
            : base("name=ShoeShopEntity")
        {
        }

        public virtual DbSet<OrderDetailss> OrderDetailss { get; set; }
        public virtual DbSet<Orderss> Orderss { get; set; }
        public virtual DbSet<OrderStatuses> OrderStatuses { get; set; }
        public virtual DbSet<PickUpPoints> PickUpPoints { get; set; }
        public virtual DbSet<Producers> Producers { get; set; }
        public virtual DbSet<ProductCategories> ProductCategories { get; set; }
        public virtual DbSet<ProductNamess> ProductNamess { get; set; }
        public virtual DbSet<Products> Products { get; set; }
        public virtual DbSet<Providers> Providers { get; set; }
        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }
        public virtual DbSet<UserRoles> UserRoles { get; set; }
        public virtual DbSet<Users> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Orderss>()
                .HasMany(e => e.OrderDetailss)
                .WithOptional(e => e.Orderss)
                .HasForeignKey(e => e.idOrder);

            modelBuilder.Entity<OrderStatuses>()
                .Property(e => e.status)
                .IsUnicode(false);

            modelBuilder.Entity<OrderStatuses>()
                .HasMany(e => e.Orderss)
                .WithOptional(e => e.OrderStatuses)
                .HasForeignKey(e => e.idOrderStatus);

            modelBuilder.Entity<PickUpPoints>()
                .Property(e => e.address)
                .IsUnicode(false);

            modelBuilder.Entity<PickUpPoints>()
                .HasMany(e => e.Orderss)
                .WithOptional(e => e.PickUpPoints)
                .HasForeignKey(e => e.idPickUpPoint);

            modelBuilder.Entity<Producers>()
                .Property(e => e.producerName)
                .IsUnicode(false);

            modelBuilder.Entity<Producers>()
                .HasMany(e => e.Products)
                .WithOptional(e => e.Producers)
                .HasForeignKey(e => e.idProducer);

            modelBuilder.Entity<ProductCategories>()
                .Property(e => e.categoryName)
                .IsUnicode(false);

            modelBuilder.Entity<ProductCategories>()
                .HasMany(e => e.Products)
                .WithOptional(e => e.ProductCategories)
                .HasForeignKey(e => e.idCategory);

            modelBuilder.Entity<ProductNamess>()
                .Property(e => e.productName)
                .IsUnicode(false);

            modelBuilder.Entity<ProductNamess>()
                .HasMany(e => e.Products)
                .WithOptional(e => e.ProductNamess)
                .HasForeignKey(e => e.idProductName);

            modelBuilder.Entity<Products>()
                .Property(e => e.article)
                .IsUnicode(false);

            modelBuilder.Entity<Products>()
                .Property(e => e.measurementUnit)
                .IsUnicode(false);

            modelBuilder.Entity<Products>()
                .Property(e => e.description)
                .IsUnicode(false);

            modelBuilder.Entity<Products>()
                .Property(e => e.photo)
                .IsUnicode(false);

            modelBuilder.Entity<Products>()
                .HasMany(e => e.OrderDetailss)
                .WithOptional(e => e.Products)
                .HasForeignKey(e => e.idProduct);

            modelBuilder.Entity<Providers>()
                .Property(e => e.providerName)
                .IsUnicode(false);

            modelBuilder.Entity<Providers>()
                .HasMany(e => e.Products)
                .WithOptional(e => e.Providers)
                .HasForeignKey(e => e.idProvider);

            modelBuilder.Entity<UserRoles>()
                .HasMany(e => e.Users)
                .WithOptional(e => e.UserRoles)
                .HasForeignKey(e => e.idRole);

            modelBuilder.Entity<Users>()
                .Property(e => e.fullName)
                .IsUnicode(false);

            modelBuilder.Entity<Users>()
                .Property(e => e.login)
                .IsUnicode(false);

            modelBuilder.Entity<Users>()
                .Property(e => e.password)
                .IsUnicode(false);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.Orderss)
                .WithOptional(e => e.Users)
                .HasForeignKey(e => e.idUser);
        }
    }
}
