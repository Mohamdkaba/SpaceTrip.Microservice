using Microsoft.AspNetCore.Mvc;
using SpaceTrip.Microservices.Data;
using SpaceTrip.Microservices.DTOs;
using SpaceTrip.Microservices.Models;
using SpaceTrip.Microservices.Services;

namespace SpaceTrip.Microservices.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public UsersController(AppDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        // INSCRIPTION
        [HttpPost("register")]
        public IActionResult Register(UserRegisterDto dto)
        {
            if (_context.Users.Any(u => u.Email == dto.Email))
                return BadRequest("Email déjà utilisé.");

            var user = new User
            {
                Nom = dto.Nom,
                Email = dto.Email,
                MotDePasse = dto.MotDePasse,
                Role = string.IsNullOrWhiteSpace(dto.Role) ? "Client" : dto.Role // si ton DTO a Role
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok("Utilisateur créé avec succès.");
        }

        // CONNEXION (JWT)
        [HttpPost("login")]
        public IActionResult Login(UserLoginDto dto)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Email == dto.Email && u.MotDePasse == dto.MotDePasse);

            if (user == null)
                return Unauthorized("Identifiants invalides.");

            var token = _jwtService.GenerateToken(user);

            var profile = new UserProfileDto
            {
                Id = user.Id,
                Nom = user.Nom,
                Email = user.Email,
                Role = user.Role
            };

            return Ok(new
            {
                token,
                user = profile
            });
        }

        // PROFIL
        [HttpGet("{id}")]
        public IActionResult GetProfile(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound();

            return Ok(new UserProfileDto
            {
                Id = user.Id,
                Nom = user.Nom,
                Email = user.Email,
                Role = user.Role
            });
        }
    }
}
