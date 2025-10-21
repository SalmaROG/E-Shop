using System.ComponentModel.DataAnnotations;

namespace Ecommerce2.Models
{
    public class Categorie
    {
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; }
        public string Description { get; set; }

        // Relation avec Produit
        public ICollection<Produit> Produits { get; set; }=new List<Produit>();

    }
}
