using GestionScolarite.DataAccessLayer.DAO.Interfaces;
using GestionScolarite.ViewLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionScolarite.ControlLayer
{
    public class ProfesseurController
    {
        private readonly IProfesseurDAO dao;
        private readonly IProfesseurView view;


        public ProfesseurController(IProfesseurDAO dao, IProfesseurView view)
        {
            this.dao = dao;
            this.view = view;
        }

        public void ListerProfesseurs()
        {
            var profs = dao.GetAll();
            var liste = new List<(int id, string prenom, string nom)>();
            foreach (var p in profs)
            {
                liste.Add((p.Id, p.Prenom, p.Nom));
            }
            view.AfficherListe(liste);
        }

    }
}
