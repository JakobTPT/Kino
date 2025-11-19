using KooliProjekt.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace KooliProjekt.Controllers
{
    [Route("Movies")]
    public class MoviesController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            // Mock data for testing
            var movies = new List<KooliProjekt.Data.Movie>
{
    new KooliProjekt.Data.Movie
    {
        Title = "Inception",
        Description = "A thief who steals corporate secrets...",
        ImageUrl = "https://placehold.co/400x220",
        AgeRating = "PG-13",
        Format = "2D",
        Language = "EN",
        RunTimeInSeconds = 8880,
        Subtitles = new List<string>{ "EST", "RUS" }
    },
    new KooliProjekt.Data.Movie
    {
        Title = "Interstellar",
        Description = "Explorers travel through a wormhole...",
        ImageUrl = "",
        AgeRating = "PG-13",
        Format = "IMAX",
        Language = "EN",
        RunTimeInSeconds = 10140,
        Subtitles = new List<string>{ "EST" }
    }
};


            return View(movies);
        }
    }
}
//{
//    [Route("Movies")]                 //route
//    public class MoviesController : Controller
//   {
//      private readonly ApplicationDbContext _context;
//      public MoviesController(ApplicationDbContext context) => _context = context;
//
//       [HttpGet("")]                 ///Movies
//       public IActionResult Index()
//      {
//           var movies = _context.Movies.ToList();
//           return View(movies);
//       }
//   }

//}
