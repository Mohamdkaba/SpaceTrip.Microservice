namespace SpaceTrip.Microservices.Models
{
    public class ReservationItem
    {
        public int Id { get; set; }

        public string ResourceType { get; set; } = null!; // hotel, activite, fusee, etc.
        public int ResourceId { get; set; }

        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; } = null!;
    }
}
