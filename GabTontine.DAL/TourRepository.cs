using GabTontine.Models;
using Microsoft.EntityFrameworkCore;

namespace GabTontine.DAL
{
    public class TourRepository
    {
        private readonly GabTontineContext _context;

        public TourRepository(GabTontineContext context)
        {
            _context = context;
        }

        public List<Tour> GetByTontine(int tontineId)
        {
            return _context.Tours
                .Include(t => t.Membre)
                .Where(t => t.TontineId == tontineId)
                .OrderBy(t => t.Rang)
                .ToList();
        }

        public Tour? GetProchain(int tontineId)
        {
            return _context.Tours
                .Include(t => t.Membre)
                .Where(t => t.TontineId == tontineId
                    && t.Statut == "En attente")
                .OrderBy(t => t.Rang)
                .FirstOrDefault();
        }

        public void Add(Tour tour)
        {
            _context.Tours.Add(tour);
            _context.SaveChanges();
        }

        public void Update(Tour tour)
        {
            _context.Tours.Update(tour);
            _context.SaveChanges();
        }

        public void EchangerTours(int tourId1, int tourId2)
        {
            var tour1 = _context.Tours.Find(tourId1);
            var tour2 = _context.Tours.Find(tourId2);

            if (tour1 != null && tour2 != null)
            {
                int tempRang = tour1.Rang;
                tour1.Rang = tour2.Rang;
                tour2.Rang = tempRang;
                _context.SaveChanges();
            }
        }
    }
}