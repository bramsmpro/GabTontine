namespace GabTontine.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public int TontineId { get; set; }
        public int MembreId { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime DateEnvoi { get; set; }
        public string Type { get; set; } = string.Empty;
        public bool Lu { get; set; } = false;

        // Relations
        public Tontine? Tontine { get; set; }
        public Membre? Membre { get; set; }
    }
}