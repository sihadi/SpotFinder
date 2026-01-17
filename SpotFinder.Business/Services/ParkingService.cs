using SpotFinder.Business.DTOs;
using SpotFinder.Data.Models;
using SpotFinder.Data.Repositories;

namespace SpotFinder.Business.Services
{
    public class ParkingService : IParkingService
    {
        private readonly IParkingSpotRepository _spotRepository;
        private readonly IReservationRepository _reservationRepository;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IQRCodeService _qrCodeService;

        public ParkingService(
            IParkingSpotRepository spotRepository,
            IReservationRepository reservationRepository,
            IRepository<Customer> customerRepository,
            IQRCodeService qrCodeService)
        {
            _spotRepository = spotRepository;
            _reservationRepository = reservationRepository;
            _customerRepository = customerRepository;
            _qrCodeService = qrCodeService;
        }

        public async Task<DashboardDTO> GetDashboardDataAsync()
        {
            var allSpots = await _spotRepository.GetAllAsync();
            var activeReservations = await _reservationRepository.GetActiveReservationsAsync();

            var reservees = allSpots.Count(s => s.Status == SpotStatus.Reservee);
            var occupeesReelles = activeReservations.Count();

            var dashboard = new DashboardDTO
            {
                TotalPlaces = allSpots.Count(),
                PlacesDisponibles = allSpots.Count(s => s.Status == SpotStatus.Disponible),
                PlacesReservees = reservees,
                PlacesOccupeesReelles = occupeesReelles,
                PlacesOccupees = reservees + occupeesReelles,
                ReservationsActives = activeReservations.Count(),
                RevenuTotal = activeReservations.Sum(r => r.MontantTotal),
                RevenuAujourdhui = activeReservations
                    .Where(r => r.DateCreation.Date == DateTime.Today)
                    .Sum(r => r.MontantTotal),
                PlacesParType = allSpots
                    .GroupBy(s => s.Type.ToString())
                    .ToDictionary(g => g.Key, g => g.Count())
            };

            dashboard.TauxOccupation = dashboard.TotalPlaces > 0
                ? Math.Round((double)dashboard.PlacesOccupees / dashboard.TotalPlaces * 100, 1)
                : 0;

            return dashboard;
        }

        public async Task<IEnumerable<ParkingSpot>> GetAvailableSpotsAsync()
        {
            return await _spotRepository.GetAvailableSpotsAsync();
        }

        public async Task<IEnumerable<ParkingSpot>> GetAllSpotsAsync()
        {
            return await _spotRepository.GetAllAsync();
        }

        public async Task<ReservationDetailsDTO> CreateReservationAsync(CreateReservationDTO dto)
        {
            // Vérifier disponibilité
            var isAvailable = await _spotRepository.IsSpotAvailableAsync(
                dto.ParkingSpotId, dto.DateDebut, dto.DateFin);

            if (!isAvailable)
                throw new Exception("La place n'est pas disponible pour ces dates");

            // Créer ou récupérer le client
            var existingCustomers = await _customerRepository.FindAsync(c => c.Email == dto.Email);
            var customer = existingCustomers.FirstOrDefault();

            if (customer == null)
            {
                customer = new Customer
                {
                    Nom = dto.Nom,
                    Prenom = dto.Prenom,
                    Email = dto.Email,
                    Telephone = dto.Telephone,
                    Immatriculation = dto.Immatriculation
                };
                customer = await _customerRepository.AddAsync(customer);
            }

            // Calculer le prix
            var montant = await CalculatePriceAsync(dto.ParkingSpotId, dto.DateDebut, dto.DateFin);

            // Créer la réservation
            var reservation = new Reservation
            {
                NumeroReservation = GenerateReservationNumber(),
                CustomerId = customer.Id,
                ParkingSpotId = dto.ParkingSpotId,
                DateDebut = dto.DateDebut,
                DateFin = dto.DateFin,
                MontantTotal = montant,
                Status = ReservationStatus.Active
            };

            reservation = await _reservationRepository.AddAsync(reservation);

            // Générer QR Code
            var spot = await _spotRepository.GetByIdAsync(dto.ParkingSpotId);
            if (spot != null)
            {
                reservation.QRCodeData = _qrCodeService.GenerateReservationQRCode(
                    reservation.Id,
                    reservation.NumeroReservation,
                    spot.Numero,
                    reservation.DateDebut,
                    reservation.DateFin
                );
                await _reservationRepository.UpdateAsync(reservation);
            }

            // Mettre à jour le statut de la place
            if (spot != null)
            {
                spot.Status = SpotStatus.Reservee;
                await _spotRepository.UpdateAsync(spot);
            }

            return await GetReservationDetailsAsync(reservation.Id)
                ?? throw new Exception("Impossible de récupérer les détails de la réservation");
        }

        public async Task<ReservationDetailsDTO?> GetReservationDetailsAsync(int id)
        {
            var reservation = await _reservationRepository.GetReservationWithDetailsAsync(id);
            if (reservation == null) return null;

            return new ReservationDetailsDTO
            {
                Id = reservation.Id,
                NumeroReservation = reservation.NumeroReservation,
                NomClient = $"{reservation.Customer.Prenom} {reservation.Customer.Nom}",
                EmailClient = reservation.Customer.Email,
                TelephoneClient = reservation.Customer.Telephone,
                Immatriculation = reservation.Customer.Immatriculation,
                NumeroPlace = reservation.ParkingSpot.Numero,
                TypePlace = reservation.ParkingSpot.Type.ToString(),
                DateDebut = reservation.DateDebut,
                DateFin = reservation.DateFin,
                MontantTotal = reservation.MontantTotal,
                Status = reservation.Status.ToString(),
                QRCodeBase64 = reservation.QRCodeData,
                Payment = reservation.Payment != null ? new PaymentDetailsDTO
                {
                    Id = reservation.Payment.Id,
                    Montant = reservation.Payment.Montant,
                    Methode = reservation.Payment.Methode.ToString(),
                    Status = reservation.Payment.Status.ToString(),
                    DatePaiement = reservation.Payment.DatePaiement,
                    TransactionId = reservation.Payment.TransactionId
                } : null
            };
        }

        public async Task<IEnumerable<ReservationDetailsDTO>> GetActiveReservationsAsync()
        {
            var reservations = await _reservationRepository.GetActiveReservationsAsync();
            return reservations.Select(r => new ReservationDetailsDTO
            {
                Id = r.Id,
                NumeroReservation = r.NumeroReservation,
                NomClient = $"{r.Customer.Prenom} {r.Customer.Nom}",
                EmailClient = r.Customer.Email,
                TelephoneClient = r.Customer.Telephone,
                NumeroPlace = r.ParkingSpot.Numero,
                TypePlace = r.ParkingSpot.Type.ToString(),
                DateDebut = r.DateDebut,
                DateFin = r.DateFin,
                MontantTotal = r.MontantTotal,
                Status = r.Status.ToString()
            });
        }

        public async Task<decimal> CalculatePriceAsync(int spotId, DateTime dateDebut, DateTime dateFin)
        {
            var spot = await _spotRepository.GetByIdAsync(spotId);
            if (spot == null) throw new Exception("Place introuvable");

            var duration = dateFin - dateDebut;
            var hours = Math.Ceiling(duration.TotalHours);

            return spot.TarifHoraire * (decimal)hours;
        }

        private string GenerateReservationNumber()
        {
            return $"SF{DateTime.Now:yyyyMMdd}{DateTime.Now:HHmmss}{new Random().Next(100, 999)}";
        }

        public async Task CancelReservationAsync(int reservationId)
        {
            var reservation = await _reservationRepository.GetReservationWithDetailsAsync(reservationId);
            if (reservation == null)
                throw new Exception("Réservation introuvable");

            if (reservation.Status != ReservationStatus.Active)
                throw new Exception("Seules les réservations actives peuvent être annulées.");

            reservation.Status = ReservationStatus.Annulee;

            if (reservation.ParkingSpot != null)
            {
                reservation.ParkingSpot.Status = SpotStatus.Disponible;
                await _spotRepository.UpdateAsync(reservation.ParkingSpot);
            }

            await _reservationRepository.UpdateAsync(reservation);
        }
    }
}
