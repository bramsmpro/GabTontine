using GabTontine.DAL;
using GabTontine.Models;

namespace GabTontine.BLL
{
    public class MembreService
    {
        private readonly MembreRepository _membreRepo;

        public MembreService(GabTontineContext context)
        {
            _membreRepo = new MembreRepository(context);
        }

        public List<Membre> GetTousLesMembres()
        {
            return _membreRepo.GetAll();
        }

        public List<Membre> GetMembresTontine(int tontineId)
        {
            return _membreRepo.GetByTontine(tontineId);
        }

        public Membre? GetMembre(int id)
        {
            return _membreRepo.GetById(id);
        }

        public void AjouterMembre(Membre membre)
        {
            if (string.IsNullOrEmpty(membre.Nom))
                throw new Exception("Le nom du membre est obligatoire.");

            if (string.IsNullOrEmpty(membre.Telephone))
                throw new Exception("Le téléphone est obligatoire.");

            membre.DateAdhesion = DateTime.Now;
            membre.Statut = "Actif";
            _membreRepo.Add(membre);
        }

        public void ModifierMembre(Membre membre)
        {
            if (string.IsNullOrEmpty(membre.Nom))
                throw new Exception("Le nom du membre est obligatoire.");

            _membreRepo.Update(membre);
        }

        public void SusprendreMembre(int id)
        {
            var membre = _membreRepo.GetById(id);
            if (membre == null)
                throw new Exception("Membre introuvable.");

            membre.Statut = "Suspendu";
            _membreRepo.Update(membre);
        }

        public void SupprimerMembre(int id)
        {
            _membreRepo.Delete(id);
        }
    }
}