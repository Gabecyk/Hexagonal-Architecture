using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdaptersPorts.Api.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace AdaptersPorts.Api.Infrastructure.Persistence
{
    public class ProductDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
        {

        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configura a chave primária da entidade Product.
        modelBuilder.Entity<Product>().HasKey(p => p.Id);
        
        // Configura outras propriedades se necessário, como tamanho máximo de strings.
        modelBuilder.Entity<Product>()
            .Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);
    }
    }
}