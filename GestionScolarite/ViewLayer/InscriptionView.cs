using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionScolarite.ViewLayer
{
    class InscriptionView
    {

        public int AfficherMenuInscription()
        {
            Console.WriteLine("\n--- GESTION DES INSCRIPTIONS ---");
            Console.WriteLine("1. Lister les inscriptions par étudiant");
            Console.WriteLine("2. Lister les inscriptions par cours");
            Console.WriteLine("3. Ajouter une inscription");
            Console.WriteLine("4. Supprimer une inscription");
            Console.WriteLine("0. Retour au menu principal");
            Console.Write("Choix : ");
            int.TryParse(Console.ReadLine(), out int choix);
            return choix;
        }

        public (int etudiantId, int coursId, string session, int? note) SaisirInfosInscription()
        {
            Console.Write("ID étudiant : ");
            int etudiantId = Convert.ToInt32(Console.ReadLine());
            Console.Write("ID cours : ");
            int coursId = Convert.ToInt32(Console.ReadLine());
            Console.Write("Session : ");
            string session = Console.ReadLine();
            Console.Write("Note (laisser vide si aucune) : ");
            string saisieNote = Console.ReadLine();
            int? note = null;
            if (!string.IsNullOrWhiteSpace(saisieNote))
                note = int.TryParse(saisieNote, out int n) ? (int?)n : null;
            return (etudiantId, coursId, session, note);
        }

        public void AfficherListeParEtudiant(int etudiantId, List<(string code, string titre, string session, int? note)> inscriptions)
        {
            Console.WriteLine($"\nInscriptions pour l'étudiant {etudiantId} :");
            foreach (var insc in inscriptions)
            {
                Console.WriteLine($"{insc.code} - {insc.titre} | Session : {insc.session} | Note : {(insc.note.HasValue ? insc.note.ToString() : "N/A")}");
            }
        }

        public void AfficherListeParCours(int coursId, List<(string prenom, string nom, string session, int? note)> inscriptions)
        {
            Console.WriteLine($"\nInscriptions pour le cours {coursId} :");
            foreach (var insc in inscriptions)
            {
                Console.WriteLine($"{insc.prenom} {insc.nom} | Session : {insc.session} | Note : {(insc.note.HasValue ? insc.note.ToString() : "N/A")}");
            }
        }

        public (int etudiantId, int coursId, string session) DemanderCléInscription()
        {
            Console.Write("ID étudiant : ");
            int etudiantId = Convert.ToInt32(Console.ReadLine());
            Console.Write("ID cours : ");
            int coursId = Convert.ToInt32(Console.ReadLine());
            Console.Write("Session : ");
            string session = Console.ReadLine();
            return (etudiantId, coursId, session);
        }

        public void AfficherMessage(string message)
        {
            Console.WriteLine(message);
        }

    }
}
