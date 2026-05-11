using GabTontine.DAL;
using GabTontine.Models;
namespace GabTontine.BLL
{
    public class TourService
    {
        private readonly TourRepository _tourRepo;
        private readonly MembreRepository _membreRepo;

        public TourService(GabTontineContext context)
        {
            _tourRepo = new TourRepository(context);
            _membreRepo = new MembreRepository(context);
            _context = context;
        }

        public List<Tour> GetToursTontine(int tontineId)
        {
            return _tourRepo.GetByTontine(tontineId);
        }

        public Tour? GetProchainTour(int tontineId)
        {
            return _tourRepo.GetProchain(tontineId);
        }

        public void GenererToursAleatoires(int tontineId)
        {
            var membres = _membreRepo.GetByTontine(tontineId);
            if (membres.Count == 0)
                throw new Exception("Aucun membre dans cette tontine.");

            // Mélange aléatoire
            var random = new Random();
            var membresMelanges = membres.OrderBy(m => random.Next()).ToList();

            var dateAttribution = DateTime.Now;
            for (int i = 0; i < membresMelanges.Count; i++)
            {
                var tour = new Tour
                {
                    TontineId = tontineId,
                    MembreId = membresMelanges[i].Id,
                    Rang = i + 1,
                    DateAttributionPrevue = dateAttribution.AddMonths(i),
                    Statut = "En attente"
                };
                _tourRepo.Add(tour);
            }
        }

        public void EchangerTours(int tourId1, int tourId2)
        {
            _tourRepo.EchangerTours(tourId1, tourId2);
        }

        private readonly GabTontineContext _context;
        public void ValiderReception(int tourId, decimal montantRecu)
        {
            var tour = _context.Tours.Find(tourId);
            if (tour == null)
                throw new Exception("Tour introuvable.");

            tour.DateReception = DateTime.Now;
            tour.MontantRecu = montantRecu;
            tour.Statut = "Reçu";
            _context.SaveChanges();
        }
    }
}