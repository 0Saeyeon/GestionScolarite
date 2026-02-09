namespace GestionScolarite.ViewLayer
{
	public interface IProfesseurView
	{
		void AfficherListe(List<(int id, string prenom, string nom)> profs);
	}
}