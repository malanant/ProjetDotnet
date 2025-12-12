using System;
using Microsoft.AspNetCore.Identity;

namespace MVCWebApp.Models
{
    public class Article
    {
        public int Id { get; set; }
        public string Titre { get; set; } = string.Empty;
        public string Contenu { get; set; } = string.Empty;
        public DateTime DatePublication { get; set; }

        // Auteur lié à Identity
        public string? AuteurId { get; set; }
        public IdentityUser? Auteur { get; set; }

        // Commentaires liés à l'article
        public ICollection<Commentaire> Commentaires { get; set; } = new List<Commentaire>();
    }
}