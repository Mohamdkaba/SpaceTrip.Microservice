namespace SpaceTrip.Microservices.Services
{
    public class NotificationService
    {
        public string SendConfirmation(string type, string message)
        {
            if (type.ToLower() == "email")
            {
                return "Email de confirmation envoyé avec succès (simulation)";
            }

            if (type.ToLower() == "sms")
            {
                return "SMS de confirmation envoyé avec succès (simulation)";
            }

            return "Type de notification inconnu";
        }
    }
}
