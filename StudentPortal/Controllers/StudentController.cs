using Microsoft.AspNetCore.Mvc;
using StudentPortal.Models;
using StudentPortal.Repository;

namespace StudentPortal.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            var students = StudentRepository.GetAll();
            var viewModelList = students.Select(s => new Student
            {
                Id = s.Id,
                Name = s.Name,
                Course = s.Course,
                Email = s.Email
            }).ToList();

            return View(viewModelList);
        }
        public IActionResult Create()
        {
            //StudentViewModel student = new StudentViewModel();
            //student.PassingYear = DateTime.Now.Year;
            //student.Age = 22;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }

            var newStudent = new Student
            {
                Name = student.Name,
                Course = student.Course,
                Email = student.Email
            };

            StudentRepository.Add(newStudent);

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var student = StudentRepository.GetAll().FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }

            StudentRepository.Update(student);
            return RedirectToAction("Index");
        }

    }
}
