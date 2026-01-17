using Microsoft.EntityFrameworkCore;
using SpotFinder.Data.Models;

namespace SpotFinder.Data.Data
{
    public class SpotFinderContext : DbContext
    {

        public SpotFinderContext(DbContextOptions<SpotFinderContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<ParkingSpot> ParkingSpots { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration Customer
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Nom).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Prenom).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Telephone).IsRequired().HasMaxLength(20);
            });

            // Configuration ParkingSpot
            modelBuilder.Entity<ParkingSpot>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Numero).IsRequired().HasMaxLength(10);
                entity.Property(e => e.TarifHoraire).HasColumnType("decimal(18,2)");
            });

            // Configuration Reservation
            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NumeroReservation).IsRequired().HasMaxLength(50);
                entity.Property(e => e.MontantTotal).HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.Customer)
                    .WithMany(c => c.Reservations)
                    .HasForeignKey(e => e.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ParkingSpot)
                    .WithMany(p => p.Reservations)
                    .HasForeignKey(e => e.ParkingSpotId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuration Payment
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Montant).HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.Reservation)
                    .WithOne(r => r.Payment)
                    .HasForeignKey<Payment>(e => e.ReservationId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Données de test
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var spots = new List<ParkingSpot>();
            int id = 1;
            var creationDate = new DateTime(2025, 12, 23, 10, 0, 0, DateTimeKind.Local);

            // 5 places Moto
            for (int i = 1; i <= 5; i++)
            {
                creationDate = creationDate.AddSeconds(1);
                spots.Add(new ParkingSpot
                {
                    Id = id++,
                    Numero = $"M{i:D2}",
                    Type = SpotType.Moto,
                    Status = SpotStatus.Disponible,
                    Etage = "RDC",
                    TarifHoraire = 5.00m,
                    Description = "Place moto",
                    DateCreation = creationDate
                });
            }

            // 3 places Handicapé
            for (int i = 1; i <= 3; i++)
            {
                creationDate = creationDate.AddSeconds(1);
                spots.Add(new ParkingSpot
                {
                    Id = id++,
                    Numero = $"H{i:D2}",
                    Type = SpotType.Handicape,
                    Status = SpotStatus.Disponible,
                    Etage = "RDC",
                    TarifHoraire = 8.00m,
                    Description = "Place handicapé - Accès facilité",
                    DateCreation = creationDate
                });
            }

            // 4 places VIP
            for (int i = 1; i <= 4; i++)
            {
                creationDate = creationDate.AddSeconds(1);
                spots.Add(new ParkingSpot
                {
                    Id = id++,
                    Numero = $"V{i:D2}",
                    Type = SpotType.VIP,
                    Status = SpotStatus.Disponible,
                    Etage = "RDC",
                    TarifHoraire = 20.00m,
                    Description = "Place VIP - Proche entrée",
                    DateCreation = creationDate
                });
            }

            // 30 places Standard
            for (int i = 1; i <= 30; i++)
            {
                creationDate = creationDate.AddSeconds(1);
                spots.Add(new ParkingSpot
                {
                    Id = id++,
                    Numero = $"S{i:D2}",
                    Type = SpotType.Standard,
                    Status = SpotStatus.Disponible,
                    Etage = i <= 15 ? "RDC" : "Etage 1",
                    TarifHoraire = 10.00m,
                    Description = "Place standard",
                    DateCreation = creationDate
                });
            }

            modelBuilder.Entity<ParkingSpot>().HasData(spots);
        }
    }
}