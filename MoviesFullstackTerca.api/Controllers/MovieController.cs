using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviesFullstackTerca.api.Request.Movies;
using MoviesFullstackTerca.api.Services;

namespace MoviesFullstackTerca.api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MovieController : ControllerBase
{
    private readonly MovieService _movieService = new();

    [HttpPost]
    public IActionResult Create(MovieCreateRequest request)
    {
        var movieService = new MovieService();
        var isCreated = movieService.Create(request);
        if (!isCreated)
            return BadRequest("Error to create movie!");
        return Ok("Movie created with success");
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    { 
        var movieservice = new Services.MovieService();
        var movie = movieservice.GetById(id);

        if (movie is null)
            return NotFound("Movie not found!");
        return Ok(movie);
    }
}
