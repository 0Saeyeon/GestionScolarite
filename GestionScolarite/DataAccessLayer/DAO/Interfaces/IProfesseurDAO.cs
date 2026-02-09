using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionScolarite.DataAccessLayer.DAO.Interfaces
{
    public interface IProfesseurDAO
    {
        List<Professeur> GetAll();
        Professeur? GetById(int id);

    }

    public class Professeur
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }

        public Professeur(int id, string nom, string prenom)
        {
            Id = id;
            Nom = nom;
            Prenom = prenom;
        }

    }
}
