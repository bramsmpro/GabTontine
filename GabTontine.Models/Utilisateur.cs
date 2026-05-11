namespace GabTontine.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string MotDePasseHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Membre";
        public string NomComplet { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Actif { get; set; } = true;
        public int TentativesEchouees { get; set; } = 0;
        public DateTime? DerniereConnexion { get; set; }
        public int? MembreId { get; set; }

        // Relations
        public Membre? Membre { get; set; }
    }
}