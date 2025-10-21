// Importation des espaces de noms nécessaires
using System;
using System.IO;                          
using System.Threading.Tasks;            
using Microsoft.AspNetCore.Mvc;           
using Microsoft.AspNetCore.Mvc.RazorPages; 
using Microsoft.AspNetCore.Mvc.Rendering; 
using Microsoft.AspNetCore.Http;          
using Microsoft.AspNetCore.Hosting;       
using Ecommerce2.Data;                    
using Ecommerce2.Models;                  

namespace Ecommerce2.Pages.Admin.Produits
{
    // Classe qui gère la page de création d'un produit
    // Hérite de PageModel (classe de base pour les pages Razor)
    public class CreateModel : PageModel
    {
        // Service d'accès à la base de données (injection de dépendance)
        // Permet de lire/écrire dans les tables Produit et Categorie
        private readonly Ecommerce2Context _context;

        // Service d'accès à l'environnement d'hébergement (injection de dépendance)
        // Permet d'obtenir le chemin du dossier wwwroot pour sauvegarder les images
        private readonly IWebHostEnvironment _webHostEnvironment;

        // Constructeur : reçoit les dépendances injectées par ASP.NET Core
        // Ces services sont automatiquement fournis par le conteneur de dépendances
        public CreateModel(Ecommerce2Context context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;                      // Initialise l'accès à la BD
            _webHostEnvironment = webHostEnvironment; // Initialise l'accès aux chemins serveur
        }

        // [BindProperty] : Cette propriété sera automatiquement remplie avec les données du formulaire
        // Quand l'utilisateur soumet le formulaire, ASP.NET remplit automatiquement cet objet
        
        [BindProperty]
        public Produit Produit { get; set; } = default!; // default! = valeur par défaut non-null

        // [BindProperty] : Propriété liée au champ de fichier du formulaire
        // Représente le fichier image uploadé par l'utilisateur
        // Le ? indique que c'est optionnel (l'utilisateur peut ne pas uploader d'image)
        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        // Méthode appelée lors d'une requête GET (affichage initial du formulaire)
       
        public IActionResult OnGet()
        {
            // Récupère toutes les catégories depuis la base de données
            // et les transforme en SelectList pour un menu déroulant HTML
            
            ViewData["CategorieId"] = new SelectList(_context.Categorie, "Id", "Nom");

            // Retourne la page Create.cshtml pour afficher le formulaire
            return Page();
        }

        // Méthode appelée lors d'une requête POST (soumission du formulaire)
        // async : permet d'utiliser await pour les opérations asynchrones
        // Task<IActionResult> : retourne un résultat d'action de manière asynchrone
        public async Task<IActionResult> OnPostAsync()
        {
            // Vérifie si les données du formulaire sont valides
            // ModelState contient les erreurs de validation détectées
           
            if (!ModelState.IsValid)
            {
                // Le formulaire contient des erreurs

                // Recharge la liste des catégories pour le menu déroulant
                // Nécessaire car on réaffiche le formulaire
                ViewData["CategorieId"] = new SelectList(_context.Categorie, "Id", "Nom");

                // Réaffiche la page avec les erreurs de validation
                // L'utilisateur verra les messages d'erreur et pourra corriger
                return Page();
            }

            //  Le formulaire est valide, on continue

            // GESTION DE L'UPLOAD D'IMAGE

            // Construit le chemin complet du dossier où les images seront stockées
            // Path.Combine : combine intelligemment les chemins (gère les / et \)
            // _webHostEnvironment.WebRootPath : chemin du dossier wwwroot
            
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/produits");

            // Crée le dossier s'il n'existe pas déjà
            // Si le dossier existe déjà, cette méthode ne fait rien (pas d'erreur)
            Directory.CreateDirectory(uploadsFolder);

            // Vérifie si l'utilisateur a uploadé un fichier image
            if (ImageFile != null)
            {
                // GÉNÉRATION D'UN NOM DE FICHIER UNIQUE

                // Guid.NewGuid() : génère un identifiant unique universel
                //   Exemple : "a3f2e9c1-4b5a-6c7d-8e9f-0a1b2c3d4e5f"
                // Path.GetExtension(ImageFile.FileName) : récupère l'extension du fichier original
                
                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);

                // Construit le chemin complet où le fichier sera sauvegardé
                
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                //  SAUVEGARDE PHYSIQUE DU FICHIER

                // using : garantit que le stream sera fermé automatiquement à la fin
                // FileStream : crée un flux pour écrire dans un fichier
                //   - filePath : où créer le fichier
                //   - FileMode.Create : crée un nouveau fichier (écrase s'il existe)
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    // Copie le contenu du fichier uploadé vers le fichier sur le disque
                    // await : attend que l'opération se termine (ne bloque pas le serveur)
                    await ImageFile.CopyToAsync(stream);
                }
                // À ce stade, le fichier est physiquement sauvegardé sur le disque

                // SAUVEGARDE DU CHEMIN DANS LA BASE DE DONNÉES

                // On stocke le chemin RELATIF (pas le chemin absolu)
                // Chemin relatif commence par "/" et est utilisable dans le HTML
                
                Produit.ImageUrl = "/images/produits/" + uniqueFileName;
            }
            // Si ImageFile est null (pas d'image uploadée), Produit.ImageUrl reste null

            //  ENREGISTREMENT DANS LA BASE DE DONNÉES

            // Ajoute le produit à la collection "Produit" du contexte
            // À ce stade, rien n'est encore enregistré en BD (juste en mémoire)
            _context.Produit.Add(Produit);

            // Exécute toutes les modifications en attente dans la base de données
            // Ici, cela génère et exécute une requête SQL INSERT
            // await : attend que l'opération se termine
            
            await _context.SaveChangesAsync();

            // REDIRECTION

            // Redirige l'utilisateur vers la page Index (liste des produits)
            // "./Index" : chemin relatif vers Index.cshtml dans le même dossier
            // L'utilisateur verra la liste des produits avec le nouveau produit ajouté
            return RedirectToPage("./Index");
        }
    }
}