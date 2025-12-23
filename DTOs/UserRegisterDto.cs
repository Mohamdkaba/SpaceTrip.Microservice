namespace SpaceTrip.Microservices.DTOs
{
    public class UserRegisterDto
    {
        public string Nom { get; set; } = "";
        public string Email { get; set; } = "";
        public string MotDePasse { get; set; } = "";


        public string Role { get; set; } = "Client";
    }
}
