using System;

namespace MVCWebApp.Models
{
    public class Commentaire
    {
        public int Id { get; set; }
        public string Contenu { get; set; }
        public DateTime DateCommentaire { get; set; }

        // Relation vers Article
        public int ArticleId { get; set; }
        public Article? Article { get; set; }

        // Auteur du commentaire
        public int AuteurId { get; set; }
    }
}