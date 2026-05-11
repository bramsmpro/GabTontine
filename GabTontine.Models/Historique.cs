namespace GabTontine.Models
{
    public class Historique
    {
        public int Id { get; set; }
        public string Entite { get; set; } = string.Empty;
        public int EntiteId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string AncienneValeur { get; set; } = string.Empty;
        public string NouvelleValeur { get; set; } = string.Empty;
        public DateTime DateAction { get; set; }
        public int UserId { get; set; }
    }
}