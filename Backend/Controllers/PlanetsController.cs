using Microsoft.AspNetCore.Mvc;
using Backend.Models;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlanetsController : ControllerBase
{
    private static readonly List<Planet> Planets = new()
    {
        new Planet { Id = 1, Name = "Sun", Color = "#FFCC00", Radius = 3.5, DistanceFromSun = 0, OrbitalSpeed = 0, Description = "The yellow dwarf star at the heart of our system, containing 99.8% of its total mass." },
        new Planet { Id = 2, Name = "Mercury", Color = "#8a8d8f", Radius = 0.4, DistanceFromSun = 5, OrbitalSpeed = 0.04, Description = "The smallest planet and closest to the Sun, experiencing extreme temperature swings." },
        new Planet { Id = 3, Name = "Venus", Color = "#e3bb76", Radius = 0.9, DistanceFromSun = 7, OrbitalSpeed = 0.015, Description = "Earth's twin in size, choked by a thick, toxic atmosphere causing a runaway greenhouse effect." },
        new Planet { Id = 4, Name = "Earth", Color = "#2b82c9", Radius = 1.0, DistanceFromSun = 10, OrbitalSpeed = 0.01, Description = "Our home world, the only known celestial body supporting an active biosphere and liquid surface water." },
        new Planet { Id = 5, Name = "Mars", Color = "#c1440e", Radius = 0.6, DistanceFromSun = 13, OrbitalSpeed = 0.008, Description = "The Red Planet, a cold desert world covered in iron oxide dust with signs of ancient liquid water." },
        new Planet { Id = 6, Name = "Jupiter", Color = "#b07f35", Radius = 2.2, DistanceFromSun = 18, OrbitalSpeed = 0.002, Description = "A massive gas giant more than twice as substantial as all other planets combined, famous for its Great Red Spot." },
        new Planet { Id = 7, Name = "Saturn", Color = "#e2bf7d", Radius = 1.8, DistanceFromSun = 24, OrbitalSpeed = 0.0009, Description = "The jewel of the solar system, distinguished by its expansive, highly visible ice and rock ring system." },
        new Planet { Id = 8, Name = "Uranus", Color = "#4b70dd", Radius = 1.4, DistanceFromSun = 29, OrbitalSpeed = 0.0004, Description = "An ice giant tilted completely on its side, causing extreme 21-year-long seasons." },
        new Planet { Id = 9, Name = "Neptune", Color = "#274687", Radius = 1.3, DistanceFromSun = 34, OrbitalSpeed = 0.0001, Description = "A distant, dark ice giant whipped by supersonic winds." }
    };

    [HttpGet]
    public IActionResult GetPlanets() => Ok(Planets);
}
