namespace SpotFinder.Data.Models
{
    public enum SpotType
    {
        Standard = 1,
        Moto = 2,
        Handicape = 3,
        VIP = 4
    }

    public enum SpotStatus
    {
        Disponible = 1,
        Occupee = 2,
        Reservee = 3,
        Maintenance = 4
    }

    public enum PaymentMethod
    {
        CarteBancaire = 1,
        Especes = 2,
        Mobile = 3
    }

    public enum PaymentStatus
    {
        EnAttente = 1,
        Valide = 2,
        Echoue = 3,
        Rembourse = 4
    }

    public enum ReservationStatus
    {
        Active = 1,
        Terminee = 2,
        Annulee = 3
    }
}