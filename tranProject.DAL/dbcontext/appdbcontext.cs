using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.DAL.Models;
using tranProject.Models.Models;

namespace tranProject.DAL.dbcontext
{
    public class appdbcontext : IdentityDbContext<User>
    {
        public appdbcontext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<User>()
                .HasKey(u => u.Id);
            builder.Entity<Admin>()
                .HasKey(a => a.AdminId);
            builder.Entity<Product>()
                .HasKey(p => p.ProductId);
            builder.Entity<Category>()
                .HasMany(c => c.Products)
                .WithOne(builder => builder.Category)
                .HasForeignKey(p => p.CategoryId);

        }
        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductFeedBack> ProductFeedBacks { get; set; }
    }
}
