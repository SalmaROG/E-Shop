// Importation des espaces de noms nécessaires
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; // Framework ORM pour gérer la base de données

namespace Ecommerce2.Data
{
    // Classe principale du contexte de base de données
    // Elle hérite de DbContext qui est la classe de base d'Entity Framework Core
    public class Ecommerce2Context : DbContext
    {
        // Constructeur de la classe
        // Paramètre : options de configuration du contexte (chaîne de connexion, provider, etc.)
        public Ecommerce2Context(DbContextOptions<Ecommerce2Context> options)
            : base(options) // Appel du constructeur parent pour initialiser DbContext avec les options
        {
            // Le corps du constructeur est vide car toute la configuration 
            // est gérée par la classe parent DbContext
        }

        // DbSet représentant la table "Produit" dans la base de données
        // Permet d'effectuer des opérations CRUD sur les produits
        // default! indique que cette propriété sera initialisée automatiquement par EF Core
        public DbSet<Ecommerce2.Models.Produit> Produit { get; set; } = default!;

        // DbSet représentant la table "Categorie" dans la base de données
        // Permet d'effectuer des opérations CRUD sur les catégories
        // default! évite les avertissements de nullabilité du compilateur
        public DbSet<Ecommerce2.Models.Categorie> Categorie { get; set; } = default!;

        
    }
}