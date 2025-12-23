namespace SpaceTrip.Microservices.DTOs
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public List<ReservationItemDto> Resources { get; set; }
    }
}
