namespace GabTontine.Models
{
    public class Membre
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public DateTime DateAdhesion { get; set; }
        public string Statut { get; set; } = "Actif";
        public int TontineId { get; set; }

        // Relations
        public Tontine? Tontine { get; set; }
        public List<Cotisation> Cotisations { get; set; } = new();
        public List<Tour> Tours { get; set; } = new();
    }
}