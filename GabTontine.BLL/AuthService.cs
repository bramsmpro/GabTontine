using GabTontine.DAL;
using GabTontine.Models;

namespace GabTontine.BLL
{
    public class AuthService
    {
        private readonly GabTontineContext _context;
        public Utilisateur? UtilisateurConnecte { get; private set; }

        public AuthService(GabTontineContext context)
        {
            _context = context;
        }

        public bool Connecter(string login, string motDePasse)
        {
            var utilisateur = _context.Utilisateurs
                .FirstOrDefault(u => u.Login == login && u.Actif);

            if (utilisateur == null)
                return false;

            if (!BCrypt.Net.BCrypt.Verify(motDePasse, utilisateur.MotDePasseHash))
            {
                utilisateur.TentativesEchouees++;
                if (utilisateur.TentativesEchouees >= 3)
                    utilisateur.Actif = false;
                _context.SaveChanges();
                return false;
            }

            utilisateur.TentativesEchouees = 0;
            utilisateur.DerniereConnexion = DateTime.Now;
            _context.SaveChanges();

            UtilisateurConnecte = utilisateur;
            return true;
        }

        public void Deconnecter()
        {
            UtilisateurConnecte = null;
        }

        public bool EstOrganisateur()
        {
            return UtilisateurConnecte?.Role == "Organisateur";
        }
    }
}