namespace Ecommerce2.Models
{
    public class LignePanier
    {
        public int ProduitId { get; set; }
        public string NomProduit { get; set; }
        public float Prix { get; set; }
        public int Quantite { get; set; }
        public string ImageUrl { get; set; }

        public float SousTotal => Prix * Quantite;
    }
}
