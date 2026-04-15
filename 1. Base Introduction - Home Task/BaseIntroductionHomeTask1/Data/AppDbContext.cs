using BaseIntroductionHomeTask1.Models;
using System.Collections.Generic;
using System.Data.Entity;

namespace BaseIntroductionHomeTask1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base()
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
