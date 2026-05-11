using GabTontine.Models;
using Microsoft.EntityFrameworkCore;

namespace GabTontine.DAL
{
    public class GabTontineContext : DbContext
    {
        public DbSet<Invitation> Invitations { get; set; }
        public DbSet<Tontine> Tontines { get; set; }
        public DbSet<Membre> Membres { get; set; }
        public DbSet<Cotisation> Cotisations { get; set; }
        public DbSet<Tour> Tours { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Historique> Historiques { get; set; }
        public DbSet<DemandeSuppression> DemandesSuppression { get; set; }
        public DbSet<ValidationSuppression> ValidationsSuppression { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=GabTontine.db");
        }
    }
}