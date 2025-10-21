using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ecommerce2.Models;
using Ecommerce2.Data;

namespace Ecommerce2.Pages.Admin.Categories
{
    public class DetailsModel : PageModel
    {
        private readonly Ecommerce2.Data.Ecommerce2Context _context;

        public DetailsModel(Ecommerce2.Data.Ecommerce2Context context)
        {
            _context = context;
        }

        public Categorie Categorie { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categorie = await _context.Categorie.FirstOrDefaultAsync(m => m.Id == id);
            if (categorie == null)
            {
                return NotFound();
            }
            else
            {
                Categorie = categorie;
            }
            return Page();
        }
    }
}
