using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Лабораторная_работа_12.Models;

namespace Лабораторная_работа_12.Data
{
    public class Лабораторная_работа_12Context : DbContext
    {
        public Лабораторная_работа_12Context (DbContextOptions<Лабораторная_работа_12Context> options)
            : base(options)
        {
        }

        public DbSet<Лабораторная_работа_12.Models.Customer> Customer { get; set; } = default!;
        public DbSet<Лабораторная_работа_12.Models.Order> Order { get; set; } = default!;
        public DbSet<Лабораторная_работа_12.Models.Product> Product { get; set; } = default!;
    }
}
