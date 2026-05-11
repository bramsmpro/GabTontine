using GabTontine.Models;
using Microsoft.EntityFrameworkCore;

namespace GabTontine.DAL
{
    public class CotisationRepository
    {
        private readonly GabTontineContext _context;

        public CotisationRepository(GabTontineContext context)
        {
            _context = context;
        }

        public List<Cotisation> GetAll()
        {
            return _context.Cotisations
                .Include(c => c.Membre)
                .Include(c => c.Tontine)
                .ToList();
        }

        public List<Cotisation> GetByTontine(int tontineId)
        {
            return _context.Cotisations
                .Include(c => c.Membre)
                .Where(c => c.TontineId == tontineId)
                .ToList();
        }

        public List<Cotisation> GetByMembre(int membreId)
        {
            return _context.Cotisations
                .Include(c => c.Tontine)
                .Where(c => c.MembreId == membreId)
                .ToList();
        }

        public List<Cotisation> GetEnRetard()
        {
            return _context.Cotisations
                .Include(c => c.Membre)
                .Include(c => c.Tontine)
                .Where(c => c.Statut == "En attente"
                    && c.DatePrevue < DateTime.Now)
                .ToList();
        }

        public void Add(Cotisation cotisation)
        {
            _context.Cotisations.Add(cotisation);
            _context.SaveChanges();
        }

        public void Update(Cotisation cotisation)
        {
            _context.Cotisations.Update(cotisation);
            _context.SaveChanges();
        }
    }
}