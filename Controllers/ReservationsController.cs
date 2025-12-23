using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpaceTrip.Microservices.Data;
using SpaceTrip.Microservices.DTOs;
using SpaceTrip.Microservices.Models;
using System.Security.Claims;

namespace SpaceTrip.Microservices.Controllers
{
    [ApiController]
    [Route("api/reservations")]
    [Authorize] //  JWT requis
    public class ReservationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReservationsController(AppDbContext context)
        {
            _context = context;
        }

        //  CRÉATION
        [HttpPost]
        public async Task<IActionResult> CreateReservation(CreateReservationDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                return Unauthorized();

            var reservation = new Reservation
            {
                UserId = userId,
                DateReservation = DateTime.UtcNow,
                Statut = "Confirmée",
                Items = dto.Resources.Select(r => new ReservationItem
                {
                    ResourceType = r.ResourceType,
                    ResourceId = r.ResourceId
                }).ToList()
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Réservation créée avec succès." });
        }

        //  CONSULTATION
        [HttpGet]
        public async Task<IActionResult> GetMyReservations()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var reservations = await _context.Reservations
                .Include(r => r.Items)
                .Where(r => r.UserId == userId)
                .Select(r => new ReservationDto
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    Resources = r.Items.Select(i => new ReservationItemDto
                    {
                        ResourceType = i.ResourceType,
                        ResourceId = i.ResourceId
                    }).ToList()
                })
                .ToListAsync();

            return Ok(reservations);
        }

        //  MODIFICATION
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReservation(int id, CreateReservationDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var reservation = await _context.Reservations
                .Include(r => r.Items)
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (reservation == null)
                return NotFound("Réservation introuvable.");

            if (reservation.Statut == "Annulée")
                return BadRequest("Impossible de modifier une réservation annulée.");

            reservation.Items.Clear();
            reservation.Items = dto.Resources.Select(r => new ReservationItem
            {
                ResourceType = r.ResourceType,
                ResourceId = r.ResourceId
            }).ToList();

            reservation.Statut = "Modifiée";

            await _context.SaveChangesAsync();

            return Ok("Réservation modifiée avec succès.");
        }

        //  ANNULATION
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelReservation(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (reservation == null)
                return NotFound("Réservation introuvable.");

            reservation.Statut = "Annulée";
            await _context.SaveChangesAsync();

            return Ok("Réservation annulée.");
        }
    }
}
