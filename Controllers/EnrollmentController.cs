using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentEnroll.Data;
using StudentEnroll.Models;

namespace StudentEnroll.Controllers
{
    public class EnrollmentController : Controller
    {
        private readonly ApplicationDBContext _db;

        public EnrollmentController(ApplicationDBContext db)
        {
            _db = db;
        }

        // แสดงรายการ Enroll
        public IActionResult Index()
        {
            var data = _db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Courses)
                .ToList();

            return View(data);
        }

        // หน้า Create
        public IActionResult Create()
        {
            ViewBag.StudentList = new SelectList(_db.Students, "Student_Id", "FirstName");
            ViewBag.CourseList = new SelectList(_db.Courses, "Courses_Id", "Courses_Name");

            return View();
        }

        // บันทึก Enroll
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Enrollment obj)
        {
            if (ModelState.IsValid)
            {
                obj.Enroll_Date = DateTime.Now;   // เพิ่มวันที่อัตโนมัติ

                _db.Enrollments.Add(obj);
                _db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.StudentList = new SelectList(_db.Students, "Student_Id", "FirstName");
            ViewBag.CourseList = new SelectList(_db.Courses, "Courses_Id", "Courses_Name");

            return View(obj);
        }
    }
}