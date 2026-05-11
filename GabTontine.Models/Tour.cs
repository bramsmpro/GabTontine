namespace GabTontine.Models
{
    public class Tour
    {
        public int Id { get; set; }
        public int TontineId { get; set; }
        public int MembreId { get; set; }
        public int Rang { get; set; }
        public DateTime DateAttributionPrevue { get; set; }
        public DateTime? DateReception { get; set; }
        public decimal MontantRecu { get; set; }
        public string Statut { get; set; } = "En attente";

        // Relations
        public Tontine? Tontine { get; set; }
        public Membre? Membre { get; set; }
    }
}