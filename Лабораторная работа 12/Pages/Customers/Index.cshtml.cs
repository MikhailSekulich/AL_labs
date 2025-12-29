using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Лабораторная_работа_12.Data;
using Лабораторная_работа_12.Models;

namespace Лабораторная_работа_12.Pages.Customers
{
    public class IndexModel : PageModel
    {
        private readonly Лабораторная_работа_12.Data.Лабораторная_работа_12Context _context;

        public IndexModel(Лабораторная_работа_12.Data.Лабораторная_работа_12Context context)
        {
            _context = context;
        }

        public IList<Customer> Customer { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Customer = await _context.Customer.ToListAsync();
        }
    }
}
