using GabTontine.Models;
using Microsoft.EntityFrameworkCore;

namespace GabTontine.DAL
{
    public class TontineRepository
    {
        private readonly GabTontineContext _context;

        public TontineRepository(GabTontineContext context)
        {
            _context = context;
        }

        public List<Tontine> GetAll()
        {
            return _context.Tontines
                .Include(t => t.Membres)
                .Include(t => t.Cotisations)
                .Include(t => t.Tours)
                .ToList();
        }

        public Tontine? GetById(int id)
        {
            return _context.Tontines
                .Include(t => t.Membres)
                .Include(t => t.Cotisations)
                .Include(t => t.Tours)
                .FirstOrDefault(t => t.Id == id);
        }

        public void Add(Tontine tontine)
        {
            _context.Tontines.Add(tontine);
            _context.SaveChanges();
        }

        public void Update(Tontine tontine)
        {
            _context.Tontines.Update(tontine);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var tontine = GetById(id);
            if (tontine != null)
            {
                _context.Tontines.Remove(tontine);
                _context.SaveChanges();
            }
        }
    }
}