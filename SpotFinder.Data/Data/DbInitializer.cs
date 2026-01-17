using Microsoft.EntityFrameworkCore;
using SpotFinder.Data.Models;

namespace SpotFinder.Data.Data
{
    /// <summary>
    /// Classe d'initialisation de la base de données avec données de test
    /// </summary>
    public static class DbInitializer
    {
        /// <summary>
        /// Initialise la base de données et crée les données de test
        /// </summary>
        public static void Initialize(SpotFinderContext context)
        {
            // Créer la base de données si elle n'existe pas
            context.Database.EnsureCreated();

            // Vérifier si des données existent déjà
            if (context.ParkingSpots.Any())
            {
                return; // La base de données est déjà initialisée
            }

            Console.WriteLine("🔄 Initialisation de la base de données...");

            // Créer les places de parking
            SeedParkingSpots(context);

            // Sauvegarder les modifications
            context.SaveChanges();

            Console.WriteLine("✅ Base de données initialisée avec succès!");
            Console.WriteLine($"📊 {context.ParkingSpots.Count()} places créées");
        }

        /// <summary>
        /// Crée les places de parking initiales
        /// </summary>
        private static void SeedParkingSpots(SpotFinderContext context)
        {
            var spots = new List<ParkingSpot>();
            var dateCreation = DateTime.Now;

            // ========================================
            // 🏍️ PLACES MOTO (5 places)
            // ========================================
            Console.WriteLine("🏍️  Création des places Moto...");
            for (int i = 1; i <= 5; i++)
            {
                spots.Add(new ParkingSpot
                {
                    Numero = $"M{i:D2}",
                    Type = SpotType.Moto,
                    Status = SpotStatus.Disponible,
                    Etage = "RDC",
                    TarifHoraire = 5.00m,
                    Description = $"Place moto compacte n°{i} - Dimensions réduites",
                    DateCreation = dateCreation
                });
            }

            // ========================================
            // ♿ PLACES HANDICAPÉ (3 places)
            // ========================================
            Console.WriteLine("♿ Création des places Handicapé...");
            for (int i = 1; i <= 3; i++)
            {
                spots.Add(new ParkingSpot
                {
                    Numero = $"H{i:D2}",
                    Type = SpotType.Handicape,
                    Status = SpotStatus.Disponible,
                    Etage = "RDC",
                    TarifHoraire = 8.00m,
                    Description = $"Place handicapé n°{i} - Accès facilité, dimensions élargies (3.5m x 5m)",
                    DateCreation = dateCreation
                });
            }

            // ========================================
            // ⭐ PLACES VIP (4 places)
            // ========================================
            Console.WriteLine("⭐ Création des places VIP...");
            for (int i = 1; i <= 4; i++)
            {
                spots.Add(new ParkingSpot
                {
                    Numero = $"V{i:D2}",
                    Type = SpotType.VIP,
                    Status = SpotStatus.Disponible,
                    Etage = "RDC",
                    TarifHoraire = 20.00m,
                    Description = $"Place VIP n°{i} - Proximité entrée, couvert, surveillance 24/7",
                    DateCreation = dateCreation
                });
            }

            // ========================================
            // 🚗 PLACES STANDARD (30 places)
            // ========================================
            Console.WriteLine("🚗 Création des places Standard...");
            for (int i = 1; i <= 30; i++)
            {
                var etage = i <= 15 ? "RDC" : "Etage 1";
                var description = i <= 15
                    ? $"Place standard n°{i} - Rez-de-chaussée, accès direct"
                    : $"Place standard n°{i} - Premier étage, accès par ascenseur";

                spots.Add(new ParkingSpot
                {
                    Numero = $"S{i:D2}",
                    Type = SpotType.Standard,
                    Status = SpotStatus.Disponible,
                    Etage = etage,
                    TarifHoraire = 10.00m,
                    Description = description,
                    DateCreation = dateCreation
                });
            }

            // Ajouter toutes les places à la base de données
            context.ParkingSpots.AddRange(spots);

            // Afficher un résumé
            Console.WriteLine("\n📊 RÉSUMÉ DES PLACES CRÉÉES:");
            Console.WriteLine($"   🏍️  Moto:      5 places (5 MAD/h)");
            Console.WriteLine($"   ♿ Handicapé: 3 places (8 MAD/h)");
            Console.WriteLine($"   ⭐ VIP:       4 places (20 MAD/h)");
            Console.WriteLine($"   🚗 Standard:  30 places (10 MAD/h)");
            Console.WriteLine($"   ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine($"   📦 TOTAL:     42 places\n");
        }

        /// <summary>
        /// Optionnel: Crée des clients de test
        /// </summary>
        public static void SeedTestCustomers(SpotFinderContext context)
        {
            if (context.Customers.Any())
            {
                return; // Des clients existent déjà
            }

            var customers = new List<Customer>
            {
                new Customer
                {
                    Nom = "Alaoui",
                    Prenom = "Mohammed",
                    Email = "mohammed.alaoui@email.com",
                    Telephone = "0612345678",
                    Immatriculation = "12345-A-67",
                    DateCreation = DateTime.Now
                },
                new Customer
                {
                    Nom = "Benani",
                    Prenom = "Fatima",
                    Email = "fatima.benani@email.com",
                    Telephone = "0623456789",
                    Immatriculation = "23456-B-33",
                    DateCreation = DateTime.Now
                },
                new Customer
                {
                    Nom = "Idrissi",
                    Prenom = "Ahmed",
                    Email = "ahmed.idrissi@email.com",
                    Telephone = "0634567890",
                    Immatriculation = "34567-C-20",
                    DateCreation = DateTime.Now
                }
            };

            context.Customers.AddRange(customers);
            context.SaveChanges();

            Console.WriteLine($"✅ {customers.Count} clients de test créés");
        }

        /// <summary>
        /// Nettoie toutes les données de la base
        /// </summary>
        public static void ClearDatabase(SpotFinderContext context)
        {
            Console.WriteLine("🗑️  Nettoyage de la base de données...");

            // Supprimer dans l'ordre des dépendances
            context.Payments.RemoveRange(context.Payments);
            context.Reservations.RemoveRange(context.Reservations);
            context.Customers.RemoveRange(context.Customers);
            context.ParkingSpots.RemoveRange(context.ParkingSpots);

            context.SaveChanges();

            Console.WriteLine("✅ Base de données nettoyée");
        }

        /// <summary>
        /// Réinitialise complètement la base de données
        /// </summary>
        public static void ResetDatabase(SpotFinderContext context)
        {
            Console.WriteLine("🔄 Réinitialisation de la base de données...");

            ClearDatabase(context);
            Initialize(context);

            Console.WriteLine("✅ Base de données réinitialisée");
        }
    }
}