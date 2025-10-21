using Ecommerce2.Models;
using Ecommerce2.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class PanierModel : PageModel
{
    private readonly Panier _panier;

    public List<LignePanier> LignesPanier { get; set; } = new();
    public float Total { get; set; }

    public PanierModel(Panier panier)
    {
        _panier = panier;
    }

    public void OnGet()
    {
        LignesPanier = _panier.ObtenirPanier();
        Total = _panier.ObtenirTotal();
    }

    //  Ajouter quantité
    // Le paramètre s'appelle "ProduitId" 
    public IActionResult OnPostAjouter(int ProduitId)
    {
        var ligne = _panier.ObtenirPanier()
            .FirstOrDefault(l => l.ProduitId == ProduitId);

        if (ligne != null)
        {
            _panier.ModifierQuantite(ProduitId, ligne.Quantite + 1);
        }

        return RedirectToPage();
    }

    //Retirer quantité
    public IActionResult OnPostRetirer(int ProduitId)
    {
        var ligne = _panier.ObtenirPanier()
            .FirstOrDefault(l => l.ProduitId == ProduitId);

        if (ligne != null && ligne.Quantite > 1)
        {
            _panier.ModifierQuantite(ProduitId, ligne.Quantite - 1);
        }

        return RedirectToPage();
    }

    // Supprimer produit
    public IActionResult OnPostSupprimer(int ProduitId)
    {
        _panier.SupprimerDuPanier(ProduitId);
        return RedirectToPage();
    }

    // Vider panier
    public IActionResult OnPostVider()
    {
        _panier.ViderPanier();
        return RedirectToPage();
    }
}
