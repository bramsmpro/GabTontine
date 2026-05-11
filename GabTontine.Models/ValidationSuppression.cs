namespace GabTontine.Models
{
    public class ValidationSuppression
    {
        public int Id { get; set; }
        public int DemandeSuppressionId { get; set; }
        public int MembreId { get; set; }
        public DateTime DateValidation { get; set; }
        public bool Accepte { get; set; }
        public string Commentaire { get; set; } = string.Empty;

        // Relations
        public DemandeSuppression? DemandeSuppression { get; set; }
        public Membre? Membre { get; set; }
    }
}