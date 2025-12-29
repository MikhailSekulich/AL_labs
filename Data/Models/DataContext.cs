using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Data.Models
{
    public class DataContext : DbContext
    {
        public DataContext (DbContextOptions<DataContext> options)
            : base(options)
        {
        }

        public DbSet<Data.Models.Customer> Customer { get; set; } = default!;
        public DbSet<Data.Models.Order> Order { get; set; } = default!;
        public DbSet<Data.Models.Product> Product { get; set; } = default!;
    }
}
