using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Data;
using KooliProjekt.Models;

namespace Frieren.Controllers;

public class SeansiajadController : Controller
{
    public IActionResult Index()
    {
        // Hardcoded sample data form Frieren 
        var seansid = new List<Seansiajad>
        {
            new Seansiajad
            {
                Id = 1,
                KinoNimi = "Apollo Kino",
                Saal = "1",
                ReleaseDate = DateTime.Today.AddDays(1),
                Formaat = "3D",
                Keel = "Eesti",
                Subtiitrid = "Inglise",
                VabuKohti = 50,
                Film = "Frieren"
            },
            new Seansiajad
            {
                Id = 2,
                KinoNimi = "Cinamon",
                Saal = "2",
                ReleaseDate = DateTime.Today.AddDays(2),
                Formaat = "2D",
                Keel = "Inglise",
                Subtiitrid = "Eesti",
                VabuKohti = 35,
                Film = "Uma Musume Beginning of a New Era"
            }
        };

        //give the list to the Frieren
        return View(seansid);

    }
}


