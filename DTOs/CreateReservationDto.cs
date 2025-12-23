namespace SpaceTrip.Microservices.DTOs
{
    public class CreateReservationDto
    {
        public List<ReservationItemDto> Resources { get; set; } = new();
    }
}
