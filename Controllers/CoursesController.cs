using Microsoft.AspNetCore.Mvc;
using StudentEnroll.Data;
using StudentEnroll.Models;

namespace StudentEnroll.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ApplicationDBContext _db;

        public CoursesController(ApplicationDBContext db)
        {
            _db = db;
        }

        public IActionResult Index(int page = 1)
        {
            int pageSize = 5;

            var courses = _db.Courses
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = Math.Ceiling((double)_db.Courses.Count() / pageSize);

            return View(courses);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Courses obj)
        {
            if (ModelState.IsValid)
            {
                _db.Courses.Add(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(obj);
        }


        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();

            var obj = _db.Courses.Find(id);

            if (obj == null)
                return NotFound();

            return View(obj);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int? id)
        {
            var obj = _db.Courses.Find(id);

            if (obj == null)
                return NotFound();

            _db.Courses.Remove(obj);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}