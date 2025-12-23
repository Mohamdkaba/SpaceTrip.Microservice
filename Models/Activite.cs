namespace SpaceTrip.Microservices.Models
{
    public class Activite
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }
        public decimal Prix { get; set; }
        public string Destination { get; set; }
    }
}
