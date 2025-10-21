using Cinema.Data;
using Microsoft.AspNetCore.Mvc;
using Cinema.Models;
using Cinema.Models.ViewModels;

namespace Cinema.Controllers
{
    public class ActorController : Controller
    {
        private ApplicationDbContext _dbContext = new ApplicationDbContext();


        public IActionResult Index()
        {
            var actors = _dbContext.Actors.ToList();

            indexVM m = new indexVM() { Actors = actors };
            return View(m);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateActor(Actors actor, IFormFile file22)
        {

            if (file22 is not null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file22.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\assets", fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    file22.CopyTo(stream);
                }

                actor.Image = fileName;
            }
            _dbContext.Actors.Add(actor);
            _dbContext.SaveChanges();
            return RedirectToAction("index");
        }


        public IActionResult Delete(int id)
        {
            var actor = _dbContext.Actors.FirstOrDefault(x => x.Id == id);
            _dbContext.Actors.Remove(actor);
            _dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var actor = _dbContext.Actors.FirstOrDefault(x => x.Id == id);
            if (actor == null)
                return NotFound();

            return View(actor);
        }

        [HttpPost]
        public IActionResult Edit(Actors actor, IFormFile? file22)
        {
            var oldActor = _dbContext.Actors.FirstOrDefault(x => x.Id == actor.Id);
            if (oldActor == null)
                return NotFound();

            if (file22 is not null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file22.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\assets", fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    file22.CopyTo(stream);
                }
                oldActor.Image = fileName;
            }

            oldActor.Name = oldActor.Name;

            _dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

    }
}
