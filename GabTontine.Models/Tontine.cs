namespace GabTontine.Models
{
    public class Tontine
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public decimal Montant { get; set; }
        public string Frequence { get; set; } = string.Empty;
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public string Statut { get; set; } = "Brouillon";
        public int OrganisateurId { get; set; }

        // Relations
        public List<Membre> Membres { get; set; } = new();
        public List<Cotisation> Cotisations { get; set; } = new();
        public List<Tour> Tours { get; set; } = new();
    }
}