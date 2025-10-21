using System.ComponentModel.DataAnnotations;

namespace Ecommerce2.Models
{
    public class Produit
    {
        public int Id { get; set; }
        [Required]
        public string Nom { get; set; }

        public string Description { get; set; }
        [Required]
        public float Prix { get; set; }
        [Required]
        public int Stock { get; set; }
        public string ?ImageUrl { get; set; }

        // Relation avec Catégorie
        public int CategorieId { get; set; }
        public Categorie? Categorie { get; set; }

    }
}
