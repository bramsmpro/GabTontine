namespace GabTontine.Models
{
    public class Cotisation
    {
        public int Id { get; set; }
        public int TontineId { get; set; }
        public int MembreId { get; set; }
        public decimal Montant { get; set; }
        public DateTime DatePrevue { get; set; }
        public DateTime? DatePaiement { get; set; }
        public string Statut { get; set; } = "En attente";
        public decimal Penalite { get; set; } = 0;
        public string ModePaiement { get; set; } = string.Empty;

        // Relations
        public Tontine? Tontine { get; set; }
        public Membre? Membre { get; set; }
    }
}