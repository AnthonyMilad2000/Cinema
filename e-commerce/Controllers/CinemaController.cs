using Microsoft.AspNetCore.Mvc;
using Cinema.Data;
using Cinema.Models;
using Cinema.Models.ViewModels;

namespace Cinema.Controllers
{
    public class CinemaController : Controller
    {
        private ApplicationDbContext _dbContext = new ApplicationDbContext();
        public IActionResult Index()
        {
            var cinema = _dbContext.Cinemas.ToList();

            indexVM m = new indexVM() { Cinemas = cinema };
            return View(m);
        }
 

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCinema(Cinemas cinema, IFormFile file22)
        {

            if (file22 is not null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file22.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\assets", fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    file22.CopyTo(stream);
                }

                cinema.Image = fileName;
            }
            _dbContext.Cinemas.Add(cinema);
            _dbContext.SaveChanges();
            return RedirectToAction("index");
        }


        public IActionResult Delete(int id)
        {
            var cinema = _dbContext.Cinemas.FirstOrDefault(x => x.Id == id);
            _dbContext.Cinemas.Remove(cinema);
            _dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var cinema = _dbContext.Cinemas.FirstOrDefault(x => x.Id == id);
            if (cinema == null)
                return NotFound();

            return View(cinema);
        }

        [HttpPost]
        public IActionResult Edit(Cinemas cinema, IFormFile? file22)
        {
            var oldCinema = _dbContext.Cinemas.FirstOrDefault(x => x.Id == cinema.Id);
            if (oldCinema == null)
                return NotFound();

            if (file22 is not null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file22.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\assets", fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    file22.CopyTo(stream);
                }
                oldCinema.Image = fileName;
            }

            oldCinema.Name = cinema.Name;

            _dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

    }
}