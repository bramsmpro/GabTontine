using GabTontine.Models;
using Microsoft.EntityFrameworkCore;

namespace GabTontine.DAL
{
    public class MembreRepository
    {
        private readonly GabTontineContext _context;

        public MembreRepository(GabTontineContext context)
        {
            _context = context;
        }

        public List<Membre> GetAll()
        {
            return _context.Membres
                .Include(m => m.Tontine)
                .Include(m => m.Cotisations)
                .ToList();
        }

        public List<Membre> GetByTontine(int tontineId)
        {
            return _context.Membres
                .Include(m => m.Cotisations)
                .Where(m => m.TontineId == tontineId)
                .ToList();
        }

        public Membre? GetById(int id)
        {
            return _context.Membres
                .Include(m => m.Tontine)
                .Include(m => m.Cotisations)
                .FirstOrDefault(m => m.Id == id);
        }

        public void Add(Membre membre)
        {
            _context.Membres.Add(membre);
            _context.SaveChanges();
        }

        public void Update(Membre membre)
        {
            _context.Membres.Update(membre);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var membre = GetById(id);
            if (membre != null)
            {
                _context.Membres.Remove(membre);
                _context.SaveChanges();
            }
        }
    }
}