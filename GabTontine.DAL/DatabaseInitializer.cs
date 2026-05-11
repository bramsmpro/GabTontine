using GabTontine.Models;

namespace GabTontine.DAL
{
    public class DatabaseInitializer
    {
        public static void Initialize(GabTontineContext context)
        {
            // Crée la base de données si elle n'existe pas
            context.Database.EnsureCreated();

            // Vérifie si un utilisateur admin existe déjà
            if (context.Utilisateurs.Any())
                return;

            // Crée l'utilisateur admin par défaut
            var admin = new Utilisateur
            {
                Login = "admin",
                MotDePasseHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = "Organisateur",
                Actif = true
            };

            context.Utilisateurs.Add(admin);
            context.SaveChanges();
        }
    }
}