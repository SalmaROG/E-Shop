using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ecommerce2.Models;
using Ecommerce2.Data;

namespace Ecommerce2.Pages.Admin.Produits
{
    public class IndexModel : PageModel
    {
        private readonly Ecommerce2.Data.Ecommerce2Context _context;

        public IndexModel(Ecommerce2.Data.Ecommerce2Context context)
        {
            _context = context;
        }

        public IList<Produit> Produit { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Produit = await _context.Produit
                .Include(p => p.Categorie).ToListAsync();
        }
    }
}
