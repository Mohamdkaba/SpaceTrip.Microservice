using Microsoft.AspNetCore.Mvc;
using SpaceTrip.Microservices.Models;
using System.Collections.Generic;
using System.Linq;

namespace SpaceTrip.Microservices.Controllers
{
    [ApiController]
    [Route("api/resources")]
    public class ResourcesController : ControllerBase
    {
        // Données statiques simulant un catalogue de ressources

        private static readonly List<Destination> Destinations = new()
        {
            new Destination { Id = 1, Nom = "Lune", Description = "Satellite naturel de la Terre" },
            new Destination { Id = 2, Nom = "Mars", Description = "Planète rouge" }
        };

        private static readonly List<Hotel> Hotels = new()
        {
            new Hotel { Id = 1, Nom = "Lunar Palace", Description= "Hotel chic sur la lune", Prix = 300 },
            new Hotel { Id = 2, Nom = "Mars Resort", Description= "Hotel sur mars", Prix = 450 }
        };

        private static readonly List<Restaurant> Restaurants = new()
        {
            new Restaurant { Id = 1, Nom = "Galaxy Food", Description= "resto 5 étoile" },
            new Restaurant { Id = 2, Nom = "Cosmo Diner", Description= "offre d'exellent menu" }
        };

        private static readonly List<Activite> Activites = new()
        {
            new Activite { Id = 1, Nom = "Sortie spatiale", Description= "découvrez l'espace", Prix = 200 },
            new Activite { Id = 2, Nom = "Gravité zéro", Description= "défier l'apesenteur", Prix = 150 }
        };

        private static readonly List<Fusee> Fusees = new()
        {
            new Fusee { Id = 1, Nom = "Falcon X", Prix = 5000 },
            new Fusee { Id = 2, Nom = "StarCruiser", Prix = 8000 }
        };

        // GET /api/resources/destinations
        [HttpGet("destinations")]
        public IActionResult GetDestinations()
        {
            return Ok(Destinations);
        }

        // GET /api/resources/hotels
        [HttpGet("hotels")]
        public IActionResult GetHotels()
        {
            return Ok(Hotels);
        }

        // GET /api/resources/restaurants
        [HttpGet("restaurants")]
        public IActionResult GetRestaurants()
        {
            return Ok(Restaurants);
        }

        // GET /api/resources/activites
        [HttpGet("activites")]
        public IActionResult GetActivites()
        {
            return Ok(Activites);
        }

        // GET /api/resources/fusees
        [HttpGet("fusees")]
        public IActionResult GetFusees()
        {
            return Ok(Fusees);
        }

        // GET /api/resources/{type}/{id}
        [HttpGet("{type}/{id:int}")]
        public IActionResult GetByType(string type, int id)
        {
            type = type.ToLower();

            return type switch
            {
                "destination" or "destinations" =>
                    Ok(Destinations.FirstOrDefault(d => d.Id == id)),

                "hotel" or "hotels" =>
                    Ok(Hotels.FirstOrDefault(h => h.Id == id)),

                "restaurant" or "restaurants" =>
                    Ok(Restaurants.FirstOrDefault(r => r.Id == id)),

                "activite" or "activites" =>
                    Ok(Activites.FirstOrDefault(a => a.Id == id)),

                "fusee" or "fusees" =>
                    Ok(Fusees.FirstOrDefault(f => f.Id == id)),

                _ => NotFound("Type de ressource invalide")
            };
        }
    }
}
