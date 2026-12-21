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
        public void SupressionTest()
        {
            CalendrierAventDbContext context = CreerContexte();

            EquipeDataProvider _equipeDataProvider = new EquipeDataProvider(context);
            ParticipantDataProvider _participantDataProvider = new ParticipantDataProvider(context);

            Equipe e1 = new Equipe { Nom = "BoB The builder" };
            context.Equipes.Add(e1);
            context.SaveChanges();
            context.ChangeTracker.Clear();


            Participant p1 = new Participant("Boss", "Baby");
            context.Participants.Add(p1);
            context.SaveChanges();
            context.ChangeTracker.Clear();


            _equipeDataProvider.AssignerParticipants(context.Participants.FirstOrDefault().Id,context.Equipes.FirstOrDefault().Id);
            _participantDataProvider.AssignerEquipe(context.Participants.FirstOrDefault().Id, context.Equipes.FirstOrDefault().Id);
            context.ChangeTracker.Clear();

            _equipeDataProvider.SupprimerEquipe(context.Equipes.FirstOrDefault().Id);
            context.ChangeTracker.Clear();

            Assert.NotNull(context.Participants.FirstOrDefault());
            Assert.Equal(p1.Id, context.Participants.FirstOrDefault().Id);

            context.Database.CloseConnection();
            context.Dispose();
        }
    }
}
