using System.ComponentModel.DataAnnotations;

namespace SpaceTrip.Microservices.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string MotDePasse { get; set; }

        public string Role { get; set; } = "Client";
    }
}
