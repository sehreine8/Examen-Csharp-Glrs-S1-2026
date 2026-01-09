using Examen_Csharp.Models;
using Microsoft.EntityFrameworkCore;

namespace Examen_Csharp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options)
            : base(options)
        {
        }



        public DbSet<AnneeScolaire> AnneeScolaires { get; set; }
        public DbSet<Classe> Classes { get; set; }
        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Années scolaires initialisées
            modelBuilder.Entity<AnneeScolaire>().HasData(
                new AnneeScolaire
                {
                    Id = 1,
                    Libelle = "2024-2025",
                    Statut = StatutAnneeScolaire.EnCours
                },
                new AnneeScolaire
                {
                    Id = 2,
                    Libelle = "2023-2024",
                    Statut = StatutAnneeScolaire.Cloturee
                }
            );

            // Classes initialisées
            modelBuilder.Entity<Classe>().HasData(
                new Classe { Id = 1, Libelle = "L1 Informatique" },
                new Classe { Id = 2, Libelle = "L2 Informatique" }
            );
        }
    }
}
