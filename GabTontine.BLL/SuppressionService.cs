using GabTontine.DAL;
using GabTontine.Models;

namespace GabTontine.BLL
{
    public class SuppressionService
    {
        private readonly GabTontineContext _context;

        public SuppressionService(GabTontineContext context)
        {
            _context = context;
        }

        public DemandeSuppression CreerDemande(int tontineId, int organisateurId)
        {
            var tontine = _context.Tontines.Find(tontineId);
            if (tontine == null)
                throw new Exception("Tontine introuvable.");

            // Vérifier si une demande existe déjà
            var demandeExistante = _context.DemandesSuppression
                .FirstOrDefault(d => d.TontineId == tontineId && d.Statut == "En attente");
            if (demandeExistante != null)
                throw new Exception("Une demande de suppression est déjà en cours.");

            var membres = _context.Membres
                .Where(m => m.TontineId == tontineId)
                .ToList();

            var demande = new DemandeSuppression
            {
                TontineId = tontineId,
                NomTontine = tontine.Nom,
                OrganisateurId = organisateurId,
                DateDemande = DateTime.Now,
                Statut = "En attente",
                NombreValidations = 0,
                NombreMembres = membres.Count
            };

            _context.DemandesSuppression.Add(demande);
            _context.SaveChanges();

            // Créer une notification pour chaque membre
            foreach (var membre in membres)
            {
                var notif = new Notification
                {
                    TontineId = tontineId,
                    MembreId = membre.Id,
                    Message = $"L'organisateur demande la suppression de la tontine \"{tontine.Nom}\". Votre validation est requise.",
                    DateEnvoi = DateTime.Now,
                    Type = "Suppression",
                    Lu = false
                };
                _context.Notifications.Add(notif);
            }
            _context.SaveChanges();

            return demande;
        }

        public bool ValiderSuppression(int demandeId, int membreId, bool accepte, string commentaire = "")
        {
            var demande = _context.DemandesSuppression.Find(demandeId);
            if (demande == null)
                throw new Exception("Demande introuvable.");

            // Vérifier si ce membre a déjà validé
            var dejaValide = _context.ValidationsSuppression
                .Any(v => v.DemandeSuppressionId == demandeId && v.MembreId == membreId);
            if (dejaValide)
                throw new Exception("Vous avez déjà répondu à cette demande.");

            var validation = new ValidationSuppression
            {
                DemandeSuppressionId = demandeId,
                MembreId = membreId,
                DateValidation = DateTime.Now,
                Accepte = accepte,
                Commentaire = commentaire
            };
            _context.ValidationsSuppression.Add(validation);

            if (accepte)
                demande.NombreValidations++;

            // Si quelqu'un refuse → annuler la suppression
            if (!accepte)
            {
                demande.Statut = "Refusée";
                _context.SaveChanges();
                return false;
            }

            // Si tous les membres ont validé → supprimer
            if (demande.NombreValidations >= demande.NombreMembres)
            {
                demande.Statut = "Approuvée";
                _context.SaveChanges();
                SupprimerTontine(demande.TontineId);
                return true;
            }

            _context.SaveChanges();
            return false;
        }

        public DemandeSuppression? GetDemandeActive(int tontineId)
        {
            return _context.DemandesSuppression
                .FirstOrDefault(d => d.TontineId == tontineId && d.Statut == "En attente");
        }

        public List<DemandeSuppression> GetDemandesMembre(int membreId)
        {
            var tontineIds = _context.Membres
                .Where(m => m.Id == membreId)
                .Select(m => m.TontineId)
                .ToList();

            return _context.DemandesSuppression
                .Where(d => tontineIds.Contains(d.TontineId) && d.Statut == "En attente")
                .ToList();
        }

        public bool ADejaValide(int demandeId, int membreId)
        {
            return _context.ValidationsSuppression
                .Any(v => v.DemandeSuppressionId == demandeId && v.MembreId == membreId);
        }

        private void SupprimerTontine(int tontineId)
        {
            // Supprimer dans l'ordre pour respecter les contraintes FK
            var validations = _context.ValidationsSuppression
                .Where(v => v.DemandeSuppression != null &&
                    v.DemandeSuppression.TontineId == tontineId)
                .ToList();
            _context.ValidationsSuppression.RemoveRange(validations);

            var demandes = _context.DemandesSuppression
                .Where(d => d.TontineId == tontineId)
                .ToList();
            _context.DemandesSuppression.RemoveRange(demandes);

            var notifications = _context.Notifications
                .Where(n => n.TontineId == tontineId)
                .ToList();
            _context.Notifications.RemoveRange(notifications);

            var cotisations = _context.Cotisations
                .Where(c => c.TontineId == tontineId)
                .ToList();
            _context.Cotisations.RemoveRange(cotisations);

            var tours = _context.Tours
                .Where(t => t.TontineId == tontineId)
                .ToList();
            _context.Tours.RemoveRange(tours);

            var invitations = _context.Invitations
                .Where(i => i.TontineId == tontineId)
                .ToList();
            _context.Invitations.RemoveRange(invitations);

            var membres = _context.Membres
                .Where(m => m.TontineId == tontineId)
                .ToList();
            _context.Membres.RemoveRange(membres);

            var tontine = _context.Tontines.Find(tontineId);
            if (tontine != null)
                _context.Tontines.Remove(tontine);

            _context.SaveChanges();
        }
    }
}