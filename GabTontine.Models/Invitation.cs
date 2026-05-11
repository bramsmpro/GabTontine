namespace GabTontine.Models
{
    public class Invitation
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public int TontineId { get; set; }
        public string EmailInvite { get; set; } = string.Empty;
        public string NomInvite { get; set; } = string.Empty;
        public string PrenomInvite { get; set; } = string.Empty;
        public string TelephoneInvite { get; set; } = string.Empty;
        public DateTime DateEnvoi { get; set; }
        public DateTime DateExpiration { get; set; }
        public string Statut { get; set; } = "En attente";
        public int OrganisateurId { get; set; }

        // Relations
        public Tontine? Tontine { get; set; }
    }
}