namespace MVCWebApp.Models
{
    public class Utilisateur    
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string MotDePasse { get; set; }

        // Navigation properties
        public ICollection<Article> Articles { get; set; } = new List<Article>();
        public ICollection<Commentaire> Commentaires { get; set; } = new List<Commentaire>();
    }
}
