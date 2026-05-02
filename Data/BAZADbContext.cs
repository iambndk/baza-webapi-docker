using Microsoft.EntityFrameworkCore;
using BAZA.Models;

namespace BAZA.Data
{
    public class BAZADbContext : DbContext
    {
        // Конструктор принимает настройки от ASP.NET Core
        public BAZADbContext(DbContextOptions<BAZADbContext> options) : base(options) { }

        public DbSet<Threat> Threats { get; set; }
        public DbSet<Attack> Attacks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Threat>(e =>
            {
                e.ToTable("Threats");
                e.HasIndex(t => t.Name).IsUnique(); // Уникальный индекс (критерий ПЗ2)
            });

            modelBuilder.Entity<Attack>(e =>
            {
                e.ToTable("Attacks");
                e.HasOne(a => a.Threat)
                 .WithMany(t => t.Attacks)
                 .HasForeignKey(a => a.ThreatId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}