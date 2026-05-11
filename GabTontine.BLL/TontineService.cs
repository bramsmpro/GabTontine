using GabTontine.DAL;
using GabTontine.Models;

namespace GabTontine.BLL
{
    public class TontineService
    {
        private readonly TontineRepository _tontineRepo;

        public TontineService(GabTontineContext context)
        {
            _tontineRepo = new TontineRepository(context);
        }

        public List<Tontine> GetToutesLesTontines()
        {
            return _tontineRepo.GetAll();
        }

        public Tontine? GetTontine(int id)
        {
            return _tontineRepo.GetById(id);
        }

        public void CreerTontine(Tontine tontine)
        {
            if (string.IsNullOrEmpty(tontine.Nom))
                throw new Exception("Le nom de la tontine est obligatoire.");

            if (tontine.Montant <= 0)
                throw new Exception("Le montant doit être supérieur à 0.");

            if (tontine.DateDebut >= tontine.DateFin)
                throw new Exception("La date de début doit être avant la date de fin.");

            tontine.Statut = "En cours";
            _tontineRepo.Add(tontine);
        }

        public void ModifierTontine(Tontine tontine)
        {
            if (string.IsNullOrEmpty(tontine.Nom))
                throw new Exception("Le nom de la tontine est obligatoire.");

            _tontineRepo.Update(tontine);
        }

        public void SupprimerTontine(int id)
        {
            _tontineRepo.Delete(id);
        }

        public void DemarrerTontine(int id)
        {
            var tontine = _tontineRepo.GetById(id);
            if (tontine == null)
                throw new Exception("Tontine introuvable.");

            if (tontine.Membres.Count < 2)
                throw new Exception("Il faut au moins 2 membres pour démarrer.");

            tontine.Statut = "En cours";
            _tontineRepo.Update(tontine);
        }
    }
}