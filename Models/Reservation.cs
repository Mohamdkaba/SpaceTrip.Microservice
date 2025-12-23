namespace SpaceTrip.Microservices.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;

        public DateTime DateReservation { get; set; } = DateTime.UtcNow;

        public string Statut { get; set; } = "Confirmée";

        public List<ReservationItem> Items { get; set; } = new();
    }
}
