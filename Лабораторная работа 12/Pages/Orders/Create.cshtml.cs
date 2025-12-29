using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Лабораторная_работа_12.Data;
using Лабораторная_работа_12.Models;

namespace Лабораторная_работа_12.Pages.Orders
{
    public class CreateModel : PageModel
    {
        private readonly Лабораторная_работа_12.Data.Лабораторная_работа_12Context _context;

        public CreateModel(Лабораторная_работа_12.Data.Лабораторная_работа_12Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Order Order { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Order.Add(Order);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
