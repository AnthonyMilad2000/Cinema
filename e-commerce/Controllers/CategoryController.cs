using Cinema.Data;
using Cinema.Models;
using Cinema.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Controllers
{
    public class CategoryController : Controller
    {
        private ApplicationDbContext _dbContext = new ApplicationDbContext();

      
        public IActionResult Index()
        {
            var category = _dbContext.Category.ToList();

            indexVM m = new indexVM() { Category = category };
            return View(m);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCategory(string Name)
        {
            Category category = new Category() { Title = Name };
            _dbContext.Category.Add(category);
            _dbContext.SaveChanges();
            return RedirectToAction("index");
        }
        public IActionResult Delete(int id)
        {
            var category = _dbContext.Category.FirstOrDefault(x => x.Id == id);
            _dbContext.Category.Remove(category);
            _dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var category = _dbContext.Category.FirstOrDefault(x => x.Id == id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost]
        public IActionResult Edit(Category category)
        {
            var oldCaetgroy = _dbContext.Category.FirstOrDefault(x => x.Id == category.Id);
            if (oldCaetgroy == null)
                return NotFound();



            oldCaetgroy.Title = category.Title;

            _dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }


    }
}
