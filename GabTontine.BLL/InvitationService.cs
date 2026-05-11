using GabTontine.DAL;
using GabTontine.Models;

namespace GabTontine.BLL
{
    public class InvitationService
    {
        private readonly GabTontineContext _context;

        public InvitationService(GabTontineContext context)
        {
            _context = context;
        }

        public string GenererCode()
        {
            return Guid.NewGuid().ToString("N")[..8].ToUpper();
        }

        public Invitation CreerInvitation(int tontineId, string nom, string prenom,
            string telephone, string email, int organisateurId)
        {
            var invitation = new Invitation
            {
                Code = GenererCode(),
                TontineId = tontineId,
                NomInvite = nom,
                PrenomInvite = prenom,
                TelephoneInvite = telephone,
                EmailInvite = email,
                DateEnvoi = DateTime.Now,
                DateExpiration = DateTime.Now.AddDays(7),
                Statut = "En attente",
                OrganisateurId = organisateurId
            };

            _context.Invitations.Add(invitation);
            _context.SaveChanges();
            return invitation;
        }

        public List<Invitation> GetInvitationsTontine(int tontineId)
        {
            return _context.Invitations
                .Where(i => i.TontineId == tontineId)
                .ToList();
        }

        public Invitation? GetByCode(string code)
        {
            return _context.Invitations
                .FirstOrDefault(i => i.Code == code);
        }

        public bool ValiderInvitation(string code, out Invitation? invitation)
        {
            invitation = GetByCode(code);

            if (invitation == null)
                return false;

            if (invitation.Statut != "En attente")
                return false;

            if (invitation.DateExpiration < DateTime.Now)
            {
                invitation.Statut = "Expirée";
                _context.SaveChanges();
                return false;
            }

            return true;
        }

        public void AccepterInvitation(string code)
        {
            var invitation = GetByCode(code);
            if (invitation == null) return;

            invitation.Statut = "Acceptée";
            _context.SaveChanges();
        }

        public void AnnulerInvitation(int id)
        {
            var invitation = _context.Invitations.Find(id);
            if (invitation == null) return;

            invitation.Statut = "Annulée";
            _context.SaveChanges();
        }
    }
}