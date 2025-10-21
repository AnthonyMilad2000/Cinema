using Cinema.Data;
using Cinema.Models;
using Cinema.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _dbContext = new ApplicationDbContext();

        public IActionResult Index()
        {
            var movies = _dbContext.Movie
      .Include(m => m.SubImages)
      .Include(m => m.Schedules)
      .ToList();

            

            indexVM m = new indexVM() { Movie = movies };
            return View(m);
        }


        public IActionResult Create()
        {
            ViewBag.Categories = _dbContext.Category.ToList();
            ViewBag.Cinemas = _dbContext.Cinemas.ToList();
            ViewBag.Actors = _dbContext.Actors.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Movie movie, IFormFile mainImage, List<DateTime> ShowTimes, List<IFormFile> subImages, List<int> ActorIds)
        {
            if (mainImage != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(mainImage.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/assets", fileName);
                using (var stream = System.IO.File.Create(path))
                {
                    mainImage.CopyTo(stream);
                }
                movie.MainImage = fileName;
            }

            if (subImages != null && subImages.Any())
            {
                movie.SubImages = new List<MovieImage>();
                foreach (var img in subImages)
                {
                    var subFileName = Guid.NewGuid() + Path.GetExtension(img.FileName);
                    var subPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/assets", subFileName);
                    using (var stream = System.IO.File.Create(subPath))
                    {
                        img.CopyTo(stream);
                    }
                    movie.SubImages.Add(new MovieImage { ImagePath = subFileName });
                }
            }

            _dbContext.Movie.Add(movie);
            _dbContext.SaveChanges();

            if (ShowTimes != null && ShowTimes.Any())
            {
                movie.Schedules = ShowTimes.Select(t => new MovieSchedule { ShowTime = t, MovieId = movie.Id }).ToList();
                _dbContext.MovieSchedules.AddRange(movie.Schedules);
            }

            if (ActorIds != null && ActorIds.Any())
            {
                movie.MovieActors = ActorIds.Select(id => new MovieActors
                {
                    MovieId = movie.Id,
                    ActorId = id
                }).ToList();

                _dbContext.MovieActors.AddRange(movie.MovieActors);
            }

            _dbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var movie = _dbContext.Movie
                .Include(m => m.SubImages)
                .Include(m => m.Schedules)
                .Include(m => m.MovieActors)
                .FirstOrDefault(x => x.Id == id);

            if (movie == null)
                return NotFound();

            movie.ActorIds = movie.MovieActors.Select(ma => ma.ActorId).ToList();

            ViewBag.Categories = _dbContext.Category.ToList();
            ViewBag.Cinemas = _dbContext.Cinemas.ToList();
            ViewBag.Actors = _dbContext.Actors.ToList();

            return View(movie);
        }

        [HttpPost]
        
        public IActionResult Edit(Movie movie, IFormFile? mainImage, List<IFormFile>? subImages, List<DateTime>? ShowTimes, List<int>? ActorIds)
        {
            var oldMovie = _dbContext.Movie
                .Include(m => m.SubImages)
                .Include(m => m.Schedules)
                .Include(m => m.MovieActors)
                .FirstOrDefault(x => x.Id == movie.Id);

            if (oldMovie == null)
                return NotFound();

            oldMovie.Name = movie.Name;
            oldMovie.Description = movie.Description;
            oldMovie.Price = movie.Price;
            oldMovie.Status = Request.Form["Status"] == "true";
            oldMovie.CategoryId = movie.CategoryId;
            oldMovie.CinemaId = movie.CinemaId;

            if (mainImage != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(mainImage.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/assets", fileName);
                using (var stream = System.IO.File.Create(path))
                {
                    mainImage.CopyTo(stream);
                }
                oldMovie.MainImage = fileName;
            }

            if (subImages != null && subImages.Any())
            {
                foreach (var img in subImages)
                {
                    var subFileName = Guid.NewGuid() + Path.GetExtension(img.FileName);
                    var subPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/assets", subFileName);
                    using (var stream = System.IO.File.Create(subPath))
                    {
                        img.CopyTo(stream);
                    }
                    oldMovie.SubImages.Add(new MovieImage { ImagePath = subFileName });
                }
            }

            oldMovie.Schedules.Clear();
            if (ShowTimes != null && ShowTimes.Any())
            {
                oldMovie.Schedules = ShowTimes.Select(t => new MovieSchedule { ShowTime = t }).ToList();
            }

            oldMovie.MovieActors.Clear();
            if (ActorIds != null && ActorIds.Any())
            {
                oldMovie.MovieActors = ActorIds.Select(id => new MovieActors { ActorId = id }).ToList();
            }

            _dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult DeleteSubImage(int id)
        {
            var subImage = _dbContext.MovieImages.FirstOrDefault(x => x.Id == id);
            if (subImage == null)
                return NotFound();

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/assets", subImage.ImagePath);
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);

            _dbContext.MovieImages.Remove(subImage);
            _dbContext.SaveChanges();

            return Json(new { success = true });
        }
        [HttpPost]
        public IActionResult DeleteShowTime(int id)
        {
            var show = _dbContext.MovieSchedules.FirstOrDefault(x => x.Id == id);
            if (show == null)
                return Json(new { success = false });

            _dbContext.MovieSchedules.Remove(show);
            _dbContext.SaveChanges();

            return Json(new { success = true });
        }
        public IActionResult Delete(int id)
        {
            var movie = _dbContext.Movie.FirstOrDefault(x => x.Id == id);
            _dbContext.Movie.Remove(movie);
            _dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }


    }
}
