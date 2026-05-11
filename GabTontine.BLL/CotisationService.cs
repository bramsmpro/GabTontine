using GabTontine.DAL;
using GabTontine.Models;

namespace GabTontine.BLL
{
    public class CotisationService
    {
        private readonly CotisationRepository _cotisationRepo;
        private readonly TontineRepository _tontineRepo;

        public CotisationService(GabTontineContext context)
        {
            _cotisationRepo = new CotisationRepository(context);
            _tontineRepo = new TontineRepository(context);
        }

        public List<Cotisation> GetCotisationsTontine(int tontineId)
        {
            return _cotisationRepo.GetByTontine(tontineId);
        }

        public List<Cotisation> GetCotisationsMembre(int membreId)
        {
            return _cotisationRepo.GetByMembre(membreId);
        }

        public List<Cotisation> GetCotisationsEnRetard()
        {
            return _cotisationRepo.GetEnRetard();
        }

        public void EnregistrerPaiement(Cotisation cotisation)
        {
            if (cotisation.Montant <= 0)
                throw new Exception("Le montant doit être supérieur à 0.");

            cotisation.DatePaiement = DateTime.Now;
            cotisation.Statut = "Payé";
            _cotisationRepo.Update(cotisation);
        }

        public void AppliquerPenalites(int tontineId, decimal tauxPenalite)
        {
            var cotisationsEnRetard = _cotisationRepo.GetEnRetard()
                .Where(c => c.TontineId == tontineId)
                .ToList();

            foreach (var cotisation in cotisationsEnRetard)
            {
                cotisation.Penalite = cotisation.Montant * tauxPenalite / 100;
                cotisation.Statut = "En retard";
                _cotisationRepo.Update(cotisation);
            }
        }

        public void GenererCotisations(int tontineId)
        {
            var tontine = _tontineRepo.GetById(tontineId);
            if (tontine == null)
                throw new Exception("Tontine introuvable.");

            foreach (var membre in tontine.Membres)
            {
                var cotisation = new Cotisation
                {
                    TontineId = tontineId,
                    MembreId = membre.Id,
                    Montant = tontine.Montant,
                    DatePrevue = DateTime.Now,
                    Statut = "En attente"
                };
                _cotisationRepo.Add(cotisation);
            }
        }
    }
}