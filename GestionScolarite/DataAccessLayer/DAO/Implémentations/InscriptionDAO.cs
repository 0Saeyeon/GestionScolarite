using GestionScolarite.DataAccessLayer.DAO.Interfaces;
using GestionScolarite.ModelLayer;
using Microsoft.Data.SqlClient;


namespace GestionScolarite.DataAccessLayer.DAO.Implémentations
{
    internal class InscriptionDAO : IInscriptionDAO
    {
        private readonly SqlConnection connection;
        private readonly IDao<Etudiant> etudiantDAO;
        private readonly IDao<Cours> coursDAO;

        //injection des dépendances
        public InscriptionDAO(SqlConnection connection, IDao<Etudiant> etudiantDAO, IDao<Cours> coursDAO)
        {
            this.connection = connection;
            this.etudiantDAO = etudiantDAO;
            this.coursDAO = coursDAO;
        }

        public void Ajouter(Inscription inscription)
        {

            var requetteAjout = "INSERT INTO Inscriptions (EtudiantId, CoursId, Session, Note) VALUES (@EtudiantId, @CoursId, @Session, @Note)";
            using (var cmd = new SqlCommand(requetteAjout, connection))
            {
                cmd.Parameters.AddWithValue("@EtudiantId", inscription.Etudiant.Id);
                cmd.Parameters.AddWithValue("@CoursId", inscription.Cours.Id);
                cmd.Parameters.AddWithValue("@Session", inscription.Session);
                cmd.Parameters.AddWithValue("@Note", (object)inscription.Note ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }

        }

        public void Supprimer(Inscription inscription)
        {

            var requetteSupp = "DELETE FROM Inscriptions WHERE EtudiantId = @EtudiantId AND CoursId = @CoursId AND Session = @Session";
            using (var cmd = new SqlCommand(requetteSupp, connection))
            {
                cmd.Parameters.AddWithValue("@EtudiantId", inscription.Etudiant.Id);
                cmd.Parameters.AddWithValue("@CoursId", inscription.Cours.Id);
                cmd.Parameters.AddWithValue("@Session", inscription.Session);
                cmd.ExecuteNonQuery();
            }

        }

        public List<Inscription> GetInscriptionsParEtudiant(int etudiantId)
        {


            var liste = new List<(int etudiantId, int coursId, string session, int? note)>();
            var requette = "SELECT * FROM Inscriptions WHERE EtudiantId = @EtudiantId";
            using (var cmd = new SqlCommand(requette, connection))
            {
                cmd.Parameters.AddWithValue("@EtudiantId", etudiantId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int coursId = (int)reader["CoursId"];
                        string session = (string)reader["Session"];
                        var noteDecimal = reader["Note"] == DBNull.Value ? (decimal?)null : (decimal)reader["Note"];
                        int? noteInt = noteDecimal.HasValue ? (int?)Convert.ToInt32(noteDecimal.Value) : null;
                        liste.Add((etudiantId, coursId, session, noteInt));
                    }
                }
            }
            //  DataReader  fermé,  récupération des objets
            var result = new List<Inscription>();
            foreach (var item in liste)
            {
                var etudiant = etudiantDAO.GetById(item.etudiantId);
                var cours = coursDAO.GetById(item.coursId);
                result.Add(new Inscription(etudiant, cours, item.session, item.note));
            }
            return result;

        }

        public List<Inscription> GetInscriptionsParCours(int coursId)
        {


            var liste = new List<(int etudiantId, int coursId, string session, int? note)>();
            var requette = "SELECT * FROM Inscriptions WHERE CoursId = @CoursId";
            using (var cmd = new SqlCommand(requette, connection))
            {
                cmd.Parameters.AddWithValue("@CoursId", coursId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int etudiantId = (int)reader["EtudiantId"];
                        string session = (string)reader["Session"];
                        var noteDecimal = reader["Note"] == DBNull.Value ? (decimal?)null : (decimal)reader["Note"];
                        int? noteInt = noteDecimal.HasValue ? (int?)Convert.ToInt32(noteDecimal.Value) : null;
                        liste.Add((etudiantId, coursId, session, noteInt));
                    }
                }
            }
            // DataReader  fermé,  récupération des objets
            var result = new List<Inscription>();
            foreach (var item in liste)
            {
                var etudiant = etudiantDAO.GetById(item.etudiantId);
                var cours = coursDAO.GetById(item.coursId);
                result.Add(new Inscription(etudiant, cours, item.session, item.note));
            }
            return result
        ;
        }

        public void Supprimer(int etudiantId, int coursId, string session)
        {

            var requetteSupp = "DELETE FROM Inscriptions WHERE EtudiantId = @EtudiantId AND CoursId = @CoursId AND Session = @Session";
            using (var cmd = new SqlCommand(requetteSupp, connection))
            {
                cmd.Parameters.AddWithValue("@EtudiantId", etudiantId);
                cmd.Parameters.AddWithValue("@CoursId", coursId);
                cmd.Parameters.AddWithValue("@Session", session);
                cmd.ExecuteNonQuery();
            }

        }

    }

}



