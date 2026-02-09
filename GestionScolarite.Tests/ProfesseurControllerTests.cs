using Xunit;
using Moq;
using GestionScolarite.ControlLayer;
using GestionScolarite.DataAccessLayer.DAO.Interfaces;
using GestionScolarite.ViewLayer;
using System.Collections.Generic;

public class ProfesseurControllerTests
{
    [Fact]
    public void ListerProfesseurs_AfficheListe()
    {
        // Arrange
        var mockDao = new Mock<IProfesseurDAO>();
        var mockView = new Mock<IProfesseurView>();

        var profs = new List<Professeur>
        {
            new Professeur(1, "Jean", "Dupont"),
            new Professeur(2, "Marie", "Curie")
        };
        mockDao.Setup(d => d.GetAll()).Returns(profs);

        var controller = new ProfesseurController(mockDao.Object, mockView.Object);

        // Act
        controller.ListerProfesseurs();

        // Assert : vérifie que la vue a bien été appelée avec la bonne liste
        mockView.Verify(v => v.AfficherListe(It.IsAny<List<(int, string, string)>>()), Times.Once);
    }
}