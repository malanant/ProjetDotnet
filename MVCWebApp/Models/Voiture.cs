using Microsoft.EntityFrameworkCore;

namespace MVCWebApp.Models
{
    public class Voiture
    {
        public int Id { get; set; }
        public string? Marque { get; set; }
        public string? Modele { get; set; }
        public string? Immatriculation { get; set; }
        public string? AdresseProprietaire { get; set; }
    }
}
