using KooliProjekt.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Frieren.Controllers
{
    public class SeansiajadController : Controller
    {
        // Hardcoded list for now
        private List<Seansiajad> seansid = new List<Seansiajad>
        {
            new Seansiajad { Id = 1, KinoNimi = "Apollo Kino", Saal = "1", ReleaseDate = System.DateTime.Today.AddDays(1), Formaat = "3D", Keel = "Eesti", Subtiitrid = "Inglise", VabuKohti = 50, Film = "Frieren" },
            new Seansiajad { Id = 2, KinoNimi = "Cinamon", Saal = "2", ReleaseDate = System.DateTime.Today.AddDays(2), Formaat = "2D", Keel = "Inglise", Subtiitrid = "Eesti", VabuKohti = 35, Film = "Uma Musume Beginning of a New Era" }
        };

        public IActionResult Index()
        {
            return View(seansid);
        }

        // This is where the button should go
        public IActionResult OstaPiletid(int id)
        {
            var seans = seansid.FirstOrDefault(s => s.Id == id);
            if (seans == null) return NotFound();

            return View(seans); // Pass the selected show to a view
        }
    }
}
