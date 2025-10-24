using ECO.CORE.ENTITY;
using ECOKHAERAPP.ENTITY;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore.Migrations;
using System;

using System.IO;

namespace ceo.infra.DB
{
    public class APPDB : DbContext  
    {
        public APPDB(DbContextOptions<APPDB> options) : base(options)
        {
        }

        public APPDB()
        {
            // This is necessary ONLY for EF Core tooling (migrations, scaffolding)
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Check if the options have not been configured (meaning EF tooling is calling this)
            if (!optionsBuilder.IsConfigured)
            {
                // Load configuration from appsettings.json
                IConfigurationRoot configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .Build();

                var connectionString = configuration.GetConnectionString("DefaultConnection");

                // Apply the connection string directly
                optionsBuilder.UseSqlServer(connectionString); // Use your specific provider
            }
        }








        public class AppDbContextFactory : IDesignTimeDbContextFactory<APPDB>
        {

            public APPDB CreateDbContext(string[] args)
            {
                // 1. Load the configuration from appsettings.json
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                var connectionString = configuration.GetConnectionString("DefaultConnection");

                // Safety check to prevent the generic "Object reference" error
                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new InvalidOperationException(
                        "Connection string 'DefaultConnection' not found. " +
                        "Ensure appsettings.json is in the startup project's folder."
                    );
                }

                // 2. Configure and create options
                var builder = new DbContextOptionsBuilder<APPDB>();
                // IMPORTANT: Use your actual provider here (e.g., UseSqlServer, UseNpgsql)
                builder.UseSqlServer(connectionString);

                return new APPDB(builder.Options);
            }
        }


        //// Your DbSets go here


        // This is where you would solve the 'IFormFile' mapping error (image_fc0e24.png)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ensure the IFormFile property is ignored!
            modelBuilder.Entity<Product>()
                .Ignore(p => p.ImageData); // Replace 'ImageData' if the name changed again

            base.OnModelCreating(modelBuilder);

            // Apply precision and scale to the decimal properties to fix the warnings
            modelBuilder.Entity<CartItem>()
                .Property(c => c.Price)
                .HasPrecision(18, 2); // 18 digits total, 2 digits after the decimal point

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Shipping>()
                .Property(s => s.shippingcost)
                .HasPrecision(18, 2);
            modelBuilder.Entity<CartItem>()
        .Property(c => c.Price)
        .HasPrecision(18, 2);
           modelBuilder.Entity<Category>()
                .Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);


        }









        // Your DbSets
        public DbSet<ECO.CORE.ENTITY.Userophanagehelper> Userorphanager { get; set; }
        public DbSet<ECO.CORE.ENTITY.Userecomercer> Userecomercers { get; set; }
        public DbSet<ECO.CORE.ENTITY.RoleUserEcomercer> Uesrecomercerroles { get; set; }
        public DbSet<ECO.CORE.ENTITY.Category> Categories { get; set; }
        public DbSet<ECO.CORE.ENTITY.Product> Products { get; set; }
        public DbSet<ECO.CORE.ENTITY.Order> Orders { get; set; }
        public DbSet<ECO.CORE.ENTITY.Customer> Customers { get; set; }
        public DbSet<ECO.CORE.ENTITY.RoleOrphanageHelper> Orphanageroles { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Shipping1> Shippings { get; set; }
        public object? Users { get; internal set; }
    }
}