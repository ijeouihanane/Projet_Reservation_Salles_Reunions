using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using projet_test_res.Models;

namespace projet_test_res.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        public DbSet<Site>? Sites { get; set; }
        public DbSet<Salle>? Salles { get; set; }
        public DbSet<Reservation>? Reservations { get; set; }
        public DbSet<Equipement>? Equipements { get; set; }
        public DbSet<ReservationEquipement>? ReservationEquipements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ReservationEquipement>()
                .HasKey(re => new { re.ReservationId, re.EquipementId });

            modelBuilder.Entity<ReservationEquipement>()
                .HasOne(re => re.Reservation)
                .WithMany(r => r.ReservationEquipements)
                .HasForeignKey(re => re.ReservationId);

            modelBuilder.Entity<ReservationEquipement>()
                .HasOne(re => re.Equipement)
                .WithMany()
                .HasForeignKey(re => re.EquipementId);

            modelBuilder.Entity<Reservation>()
                 .HasOne(r => r.User)
                 .WithMany() // Assurez-vous que la classe User a une collection de réservations si nécessaire
                 .HasForeignKey(r => r.UserId)
                 .OnDelete(DeleteBehavior.Cascade);

            // Additional configurations as needed

            modelBuilder.Entity<Site>()
                .HasKey(s => s.Id);

            modelBuilder.Entity<Salle>()
                .HasKey(s => s.Id);

            // Example: Unique constraint on Equipement's Name
            modelBuilder.Entity<Equipement>()
                .HasIndex(e => e.Nom)
                .IsUnique();
        }
    }
}
