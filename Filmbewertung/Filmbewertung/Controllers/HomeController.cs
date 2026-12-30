using Filmbewertung.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Filmbewertung.Controllers
{
    public class HomeController : Controller
    {
        private readonly NetdbContext f;

        // Datenbankkontext über Dependency Injection erhalten
        public HomeController(NetdbContext context)
        {
            f = context;
        }
        public IActionResult Index()
        {
            return View(f.Films);
        }
        [HttpPost]
        public IActionResult Index(int FilmId, string Note)
        {

            FilmAbstimmung filmAbstimmung = new FilmAbstimmung();

            if (!f.Films.Any(x => x.Id == FilmId) || string.IsNullOrWhiteSpace(Note))
            {
                return View(f.Films);
            }

            filmAbstimmung.FilmId = FilmId;
            filmAbstimmung.Note = Note;
            f.FilmAbstimmungs.Add(filmAbstimmung);
            f.SaveChanges();

            var abstimmungen = f.FilmAbstimmungs
            .Where(a => a.FilmId == FilmId);
            var gruppen = abstimmungen.GroupBy(a => a.Note);
            var ergebnisse = gruppen.Select(g => new
            {
                Note = g.Key,
                Stimmen = g.Count()
            }).ToList();

            ViewBag.Ergebnisse = ergebnisse;

            ViewBag.Filmtitel = f.Films
            .First(x => x.Id == FilmId).Titel;
            return View(f.Films);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
