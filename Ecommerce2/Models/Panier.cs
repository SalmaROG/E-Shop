// Importation des bibliothèques nécessaires
using System.ComponentModel.DataAnnotations.Schema; // Pour l'attribut [NotMapped]
using System.Text.Json; // Pour sérialiser/désérialiser en JSON
using Ecommerce2.Models; // Pour accéder au modèle Produit

// [NotMapped] : Cette classe ne sera PAS créée comme table dans la BD
// C'est juste une classe utilitaire pour gérer le panier
[NotMapped]
public class Panier
{
    // Constante : nom du cookie qui stockera le panier
    private const string PANIER_COOKIE = "panier";

    // Service pour accéder aux cookies HTTP (requête/réponse)
    private readonly IHttpContextAccessor _httpContextAccessor;

    // Constructeur : reçoit le service d'accès HTTP par injection de dépendance
    public Panier(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    // Méthode pour récupérer le panier depuis les cookies
    public List<LignePanier> ObtenirPanier()
    {
        // Récupère l'objet Request (requête HTTP entrante)
        var request = _httpContextAccessor.HttpContext?.Request;

        // Vérifie si le cookie "panier" existe
        // TryGetValue tente de lire le cookie et stocke sa valeur dans cookieValue
        if (request?.Cookies.TryGetValue(PANIER_COOKIE, out var cookieValue) ?? false)
        {
            try
            {
                // Désérialise le JSON du cookie en liste de LignePanier
                // Si la désérialisation échoue, retourne une liste vide
                return JsonSerializer.Deserialize<List<LignePanier>>(cookieValue)
                    ?? new List<LignePanier>();
            }
            catch
            {
                // En cas d'erreur (JSON corrompu), retourne une liste vide
                return new List<LignePanier>();
            }
        }
        // Si le cookie n'existe pas, retourne une liste vide
        return new List<LignePanier>();
    }

    // Méthode pour ajouter un produit au panier
    public void AjouterAuPanier(Produit produit, int quantite)
    {
        // Récupère le panier actuel
        var panier = ObtenirPanier();

        // Cherche si le produit existe déjà dans le panier
        var ligne = panier.FirstOrDefault(l => l.ProduitId == produit.Id);

        if (ligne != null)
        {
            // Si le produit existe déjà, augmente seulement la quantité
            ligne.Quantite += quantite;
        }
        else
        {
            // Sinon, ajoute une nouvelle ligne au panier
            panier.Add(new LignePanier
            {
                ProduitId = produit.Id,
                NomProduit = produit.Nom,
                Prix = produit.Prix,
                Quantite = quantite,
                ImageUrl = produit.ImageUrl
            });
        }

        // Sauvegarde le panier mis à jour dans les cookies
        SauvegarderPanier(panier);
    }

    // Méthode pour supprimer un produit du panier
    public void SupprimerDuPanier(int produitId)
    {
        // Récupère le panier actuel
        var panier = ObtenirPanier();

        // Supprime toutes les lignes ayant cet ID de produit
        panier.RemoveAll(l => l.ProduitId == produitId);

        // Sauvegarde le panier modifié
        SauvegarderPanier(panier);
    }

    // Méthode pour modifier la quantité d'un produit
    public void ModifierQuantite(int produitId, int quantite)
    {
        // Récupère le panier actuel
        var panier = ObtenirPanier();

        // Trouve la ligne correspondant au produit
        var ligne = panier.FirstOrDefault(l => l.ProduitId == produitId);

        if (ligne != null)
        {
            if (quantite <= 0)
                // Si quantité <= 0, supprime le produit
                SupprimerDuPanier(produitId);
            else
                // Sinon, met à jour la quantité
                ligne.Quantite = quantite;

            // Sauvegarde les modifications
            SauvegarderPanier(panier);
        }
    }

    // Méthode pour vider complètement le panier
    public void ViderPanier()
    {
        // Supprime le cookie "panier"
        _httpContextAccessor.HttpContext?.Response.Cookies.Delete(PANIER_COOKIE);
    }

    // Méthode privée pour sauvegarder le panier dans un cookie
    private void SauvegarderPanier(List<LignePanier> panier)
    {
        // Convertit la liste en JSON (format texte)
        var json = JsonSerializer.Serialize(panier);

        // Récupère l'objet Response (réponse HTTP sortante)
        var response = _httpContextAccessor.HttpContext?.Response;

        if (response != null)
        {
            // Ajoute/met à jour le cookie avec les options suivantes :
            response.Cookies.Append(PANIER_COOKIE, json, new Microsoft.AspNetCore.Http.CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7), // Expire dans 7 jours
                HttpOnly = false, // Accessible via JavaScript (pour interactivité client)
                IsEssential = true // Cookie essentiel au fonctionnement (RGPD)
            });
        }
    }

    // Méthode pour calculer le total du panier
    public float ObtenirTotal()
    {
        // Somme tous les sous-totaux (Prix * Quantité) de chaque ligne
        return ObtenirPanier().Sum(l => l.SousTotal);
    }

    // Méthode pour compter le nombre total d'articles
    public int ObtenirNombreArticles()
    {
        // Somme toutes les quantités de chaque ligne
        return ObtenirPanier().Sum(l => l.Quantite);
    }
}