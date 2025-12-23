using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceTrip.Microservices.Data;
using SpaceTrip.Microservices.DTOs;
using SpaceTrip.Microservices.Models;

namespace SpaceTrip.Microservices.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PaymentsController(AppDbContext context)
        {
            _context = context;
        }

        // POST /api/payments
        [HttpPost]
        public async Task<IActionResult> Pay(PaymentRequestDto dto)
        {
            // 1️⃣ Vérifier que la réservation existe
            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.Id == dto.ReservationId);

            if (reservation == null)
            {
                return NotFound("Réservation introuvable.");
            }

            // 2️⃣ Simulation Stripe (sandbox)
            // ⚠️ Pas de vrai Stripe requis dans le TP2
            var transactionId = "TX-" + Guid.NewGuid().ToString().Substring(0, 8);

            var payment = new Payment
            {
                ReservationId = dto.ReservationId,
                TransactionId = transactionId,
                Status = "Paiement accepté"
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            // 3️⃣ Réponse JSON
            var response = new PaymentResponseDto
            {
                Status = payment.Status,
                TransactionId = transactionId
            };

            return Ok(response);
        }
    }
}
