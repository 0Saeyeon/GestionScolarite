using System;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GestionScolarite.ViewLayer
{
    public class ProfesseurView : IProfesseurView
    {
        public void AfficherListe(List<(int id, string prenom, string nom)> profs)
        {
            // code d’affichage réel ou fictif
            foreach (var p in profs)
            {
                Console.WriteLine($"[{p.id}] {p.prenom} {p.nom}");
            }
        }
    }
}