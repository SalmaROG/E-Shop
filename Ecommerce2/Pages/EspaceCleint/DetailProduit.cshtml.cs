using Ecommerce2.Models;
using Ecommerce2.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class DetailProduitModel : PageModel
{
    private readonly Ecommerce2Context _context;
    private readonly Panier _panier;

    public Produit Produit { get; set; }

    [BindProperty]
    public int Quantite { get; set; } = 1;

    [BindProperty]
    public int ProduitId { get; set; }  

    public DetailProduitModel(Ecommerce2Context context, Panier panier)
    {
        _context = context;
        _panier = panier;
    }

    // GET - Charger le produit
    public async Task<IActionResult> OnGetAsync(int id)
    {
        Produit = await _context.Produit
            .Include(p => p.Categorie)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (Produit == null)
            return NotFound();

        return Page();
    }

    // POST - Ajouter au panier
    public async Task<IActionResult> OnPostAsync()
    {
        // ÉTAPE 1: Récupérer le produit depuis la BD
        Produit = await _context.Produit
            .Include(p => p.Categorie)
            .FirstOrDefaultAsync(p => p.Id == ProduitId);

        //  ÉTAPE 2: Vérifier que le produit existe
        if (Produit == null)
        {
            ModelState.AddModelError(string.Empty, "Produit non trouvé");
            return Page();
        }

        //  ÉTAPE 3: Vérifier la quantité
        if (Quantite <= 0 || Quantite > Produit.Stock)
        {
            ModelState.AddModelError(string.Empty, $"Quantité invalide. Stock disponible: {Produit.Stock}");
            return Page();
        }

        //  ÉTAPE 4: Ajouter au panier
        _panier.AjouterAuPanier(Produit, Quantite);

        //  ÉTAPE 5: Rediriger vers le panier
        return RedirectToPage("Panier");
    }
}
