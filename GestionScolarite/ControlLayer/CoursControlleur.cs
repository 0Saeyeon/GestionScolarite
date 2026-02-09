using GestionScolarite.DataAccessLayer.DAO.Interfaces;
using GestionScolarite.ModelLayer;
using GestionScolarite.ViewLayer;

namespace GestionScolarite.ControlLayer
{
    internal class CoursControlleur
    {

        private readonly ICoursDAO coursDAO;
        private readonly CoursView view;

        public CoursControlleur(ICoursDAO coursDAO, CoursView view)
        {
            this.coursDAO = coursDAO;
            this.view = view;
        }

        public void GererMenuCours()
        {
            // Exemple de menu pour la gestion des cours
            bool continuer = true;
            while (continuer)
            {
                Console.WriteLine("\n--- GESTION DES COURS ---");
                Console.WriteLine("1. Lister les cours");
                Console.WriteLine("2. Ajouter un cours");
                Console.WriteLine("3. Modifier un cours");
                Console.WriteLine("4. Supprimer un cours");
                Console.WriteLine("0. Retour au menu principal");
                Console.Write("Choix : ");
                int.TryParse(Console.ReadLine(), out int choix);

                switch (choix)
                {
                    case 1:
                        // Appelle la méthode pour lister les cours
                        ListerCours();
                        break;
                    case 2:
                        // Appelle la méthode pour ajouter un cours
                        AjouterCours();
                        break;
                    case 3:
                        // Appelle la méthode pour modifier un cours
                        ModifierCours();
                        break;
                    case 4:
                        // Appelle la méthode pour supprimer un cours
                        SupprimerCours();
                        break;
                    case 0:
                        continuer = false;
                        break;
                    default:
                        Console.WriteLine("Choix invalide.");
                        break;
                }
            }
        }
        private void ListerCours()
        {
            var cours = coursDAO.GetAll();
            var liste = new List<(int id, string code, string titre)>();
            foreach (var c in cours)
            {
                liste.Add((c.Id, c.Code, c.Titre));
            }
            view.AfficherListe(liste);
        }

        private void AjouterCours()
        {
            (string code, string titre) = view.SaisirInfosCours();
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(titre))
            {
                view.AfficherMessage("Code et titre requis.");
                return;
            }
            var nouveauCours = new Cours(code, titre);
            coursDAO.Ajouter(nouveauCours);
            view.AfficherMessage("Cours ajouté.");
        }

        private void ModifierCours()
        {
            int id = view.DemanderIdCours();
            var cours = coursDAO.GetById(id);
            if (cours == null)
            {
                view.AfficherMessage("Cours introuvable.");
                return;
            }
            (string code, string titre) = view.SaisirInfosCours();
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(titre))
            {
                view.AfficherMessage("Champs invalides.");
                return;
            }
            cours.Code = code;
            cours.Titre = titre;
            coursDAO.Modifier(cours);
            view.AfficherMessage("Cours modifié.");
        }

        private void SupprimerCours()
        {
            int id = view.DemanderIdCours();
            var cours = coursDAO.GetById(id);
            if (cours == null)
            {
                view.AfficherMessage("Cours introuvable.");
                return;
            }
            coursDAO.Supprimer(id);
            view.AfficherMessage("Cours supprimé.");
        }
    }
}
