namespace GabTontine.Models
{
    public class DemandeSuppression
    {
        public int Id { get; set; }
        public int TontineId { get; set; }
        public string NomTontine { get; set; } = string.Empty;
        public int OrganisateurId { get; set; }
        public DateTime DateDemande { get; set; }
        public string Statut { get; set; } = "En attente";
        public int NombreValidations { get; set; } = 0;
        public int NombreMembres { get; set; } = 0;

        // Relations
        public Tontine? Tontine { get; set; }
        public List<ValidationSuppression> Validations { get; set; } = new();
    }
}