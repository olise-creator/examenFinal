using CalendrierAvent.Data;
using CalendrierAvent.Data.Data;
using CalendrierAvent.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CalendrierAvent.Tests
{
    public class EquipesTests
    {
        /// <summary>
        /// Crée un contexte de base de données SQLite en mémoire pour les tests.
        /// Créez ensuite vos fournisseurs de données avec ce contexte.
        /// </summary>
        /// <returns>Le contexte de base de données en mémoire</returns>
        private CalendrierAventDbContext CreerContexte()
        {
            DbContextOptions<CalendrierAventDbContext> options = new DbContextOptionsBuilder<CalendrierAventDbContext>()
                .UseSqlite("DataSource=:memory:")
                .Options;

            CalendrierAventDbContext context = new CalendrierAventDbContext(options);
            context.Database.OpenConnection();
            context.Database.EnsureCreated();

            return context;
        }
        [Fact]
        public void SuppressionsEquipe()
        {
            // Partcipant
            Participant rohan = new Participant();
            rohan.Prenom = "rohan";
            rohan.Nom = "rocoder";
            //Equipe
            Equipe barca = new Equipe();
            barca.Nom = "FCBarcelone";

           
            rohan.Equipe = barca;


            CreerContexte().Equipes.Add(barca);
            CreerContexte().SaveChanges();
            CreerContexte().ChangeTracker.Clear();
            //dataprovider
            EquipeDataProvider equipe = new EquipeDataProvider(CreerContexte());


            // Act
            equipe.SupprimerEquipe(barca.Id);
            CreerContexte().ChangeTracker.Clear();

            // Assert
            Assert.Empty(CreerContexte().Equipes.ToList());

            Participant? participantdanslabd = CreerContexte().Participants.FirstOrDefault(p => p.Id == rohan.Id);
            Assert.NotNull(participantdanslabd);
            Assert.Equal("rohan", rohan.Prenom);

            CreerContexte().Database.CloseConnection();
            CreerContexte().Dispose();
        }

    }
}
