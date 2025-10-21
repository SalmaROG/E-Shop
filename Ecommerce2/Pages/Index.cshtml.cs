using Ecommerce2.Models;
using Ecommerce2.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class IndexModel : PageModel
{
    private readonly Ecommerce2Context _context;

    public List<Produit> Produits { get; set; } = new();
    public List<Categorie> Categories { get; set; } = new();

    // AJOUTER CES PROPRIÉTÉS
    [BindProperty(SupportsGet = true)]
    public string Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategorieId { get; set; }

    public IndexModel(Ecommerce2Context context)
    {
        _context = context;
    }

    public async Task OnGetAsync()
    {
        // Récupérer les catégories
        Categories = await _context.Categorie.ToListAsync();

        // Construire la requête
        var query = _context.Produit.Include(p => p.Categorie).AsQueryable();

        //  Filtrer par catégorie
        if (CategorieId.HasValue)
        {
            query = query.Where(p => p.CategorieId == CategorieId.Value);
        }

        // Filtrer par recherche
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var searchLower = Search.ToLower();
            query = query.Where(p =>
                p.Nom.ToLower().Contains(searchLower) ||
                p.Description.ToLower().Contains(searchLower)
            );
        }

        //  Récupérer les produits
        Produits = await query.OrderByDescending(p => p.Id).ToListAsync();
    }
}
