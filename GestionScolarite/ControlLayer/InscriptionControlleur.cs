using GestionScolarite.DataAccessLayer.DAO.Interfaces;
using GestionScolarite.ModelLayer;
using GestionScolarite.ViewLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionScolarite.ControlLayer
{
    internal class InscriptionControlleur
    {

        private readonly IInscriptionDAO inscriptionDAO;
        private readonly InscriptionView view;
        private readonly IEtudiantDAO etudiantDAO;
        private readonly ICoursDAO coursDAO;

        public InscriptionControlleur(
            IInscriptionDAO inscriptionDAO,
            InscriptionView view,
            IEtudiantDAO etudiantDAO,
            ICoursDAO coursDAO)
        {
            this.inscriptionDAO = inscriptionDAO;
            this.view = view;
            this.etudiantDAO = etudiantDAO;
            this.coursDAO = coursDAO;
        }


        public void GererMenuInscription()
        {
            bool continuer = true;
            while (continuer)
            {
                Console.WriteLine("\n--- GESTION DES INSCRIPTIONS ---");
                Console.WriteLine("1. Lister les inscriptions par étudiant");
                Console.WriteLine("2. Lister les inscriptions par cours");
                Console.WriteLine("3. Ajouter une inscription");
                Console.WriteLine("4. Supprimer une inscription");
                Console.WriteLine("0. Retour au menu principal");
                Console.Write("Choix : ");
                int.TryParse(Console.ReadLine(), out int choix);

                switch (choix)
                {
                    case 1:
                        // Appelle la méthode pour lister les inscriptions par étudiant
                        ListerInscriptionsParEtudiant();
                        break;
                    case 2:
                        // Appelle la méthode pour lister les inscriptions par cours
                        ListerInscriptionsParCours();
                        break;
                    case 3:
                        // Appelle la méthode pour ajouter une inscription
                        AjouterInscription();
                        break;
                    case 4:
                        // Appelle la méthode pour supprimer une inscription
                        SupprimerInscription();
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

        private void ListerInscriptionsParEtudiant()
        {
            Console.Write("ID étudiant : ");
            int etudiantId = Convert.ToInt32(Console.ReadLine());
            var inscriptions = inscriptionDAO.GetInscriptionsParEtudiant(etudiantId);
            var liste = new List<(string code, string titre, string session, int? note)>();
            foreach (var insc in inscriptions)
            {
                liste.Add((insc.Cours.Code, insc.Cours.Titre, insc.Session, insc.Note));
            }
            view.AfficherListeParEtudiant(etudiantId, liste);
        }

        private void ListerInscriptionsParCours()
        {
            Console.Write("ID cours : ");
            int coursId = Convert.ToInt32(Console.ReadLine());
            var inscriptions = inscriptionDAO.GetInscriptionsParCours(coursId);
            var liste = new List<(string prenom, string nom, string session, int? note)>();
            foreach (var insc in inscriptions)
            {
                liste.Add((insc.Etudiant.Prenom, insc.Etudiant.Nom, insc.Session, insc.Note));
            }
            view.AfficherListeParCours(coursId, liste);
        }

        private void AjouterInscription()
        {
            var infos = view.SaisirInfosInscription();
            var etudiant = etudiantDAO.GetById(infos.etudiantId);
            var cours = coursDAO.GetById(infos.coursId);
            Console.WriteLine(etudiant == null ? "Etudiant non trouvé" : "Etudiant trouvé");
            Console.WriteLine(cours == null ? "Cours non trouvé" : "Cours trouvé");

            if (etudiant == null || cours == null)
            {
                view.AfficherMessage("Étudiant ou cours introuvable.");
                return;
            }
            var inscription = new Inscription(etudiant, cours, infos.session, infos.note);
            inscriptionDAO.Ajouter(inscription);
            view.AfficherMessage("Inscription ajoutée.");
        }

        private void SupprimerInscription()
        {
            var cle = view.DemanderCléInscription();
            inscriptionDAO.Supprimer(cle.etudiantId, cle.coursId, cle.session);
            view.AfficherMessage("Inscription supprimée.");
        }

    }
}
