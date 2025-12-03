using Microsoft.EntityFrameworkCore;

namespace ProjetRH.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        public DbSet<Employe> Employes { get; set; }
        public DbSet<Departement> Departements { get; set; }
        public DbSet<Absence> Absences { get; set; }
        public DbSet<Performance> Performances { get; set; }
        public DbSet<Formation> Formations { get; set; }
        public DbSet<Rapport> Rapports { get; set; }
        public DbSet<Prediction> Predictions { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Alerte> Alertes { get; set; }
        public DbSet<ModeleML> ModelesML { get; set; }
    }
}
