using Microsoft.AspNetCore.Mvc;
using CURD.Models;

namespace CURD.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _db;

        public StudentController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var studentList = _db.Students.ToList();
            return View(studentList);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Student obj)
        {
            if (ModelState.IsValid)
            {
                _db.Students.Add(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Edit(int id)
        {
            if (id == 0) return NotFound();
            var student = _db.Students.Find(id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost]
        public IActionResult DeletePost(int id)
        {
            var obj = _db.Students.Find(id);
            if (obj == null) return NotFound();

            _db.Students.Remove(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Edit(Student obj)
        {
            if (ModelState.IsValid)
            {
                _db.Students.Update(obj); // Ye line database mein record update karti hai
                _db.SaveChanges();        // Ye changes ko save karti hai
                return RedirectToAction("Index");
            }
            return View(obj);
        }
    }
}