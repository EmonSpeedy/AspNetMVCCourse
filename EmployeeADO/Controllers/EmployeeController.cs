using EmployeeADO.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeADO.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeDataAccessLayer _dataAccessLayer;

        public EmployeeController()
        {
            _dataAccessLayer = new EmployeeDataAccessLayer();
        }

        public IActionResult Index()
        {
            var employees = _dataAccessLayer.GetEmployees();
            return View(employees);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee emp)
        {
            if(ModelState.IsValid)
            {
                _dataAccessLayer.AddEmployee(emp);
                return RedirectToAction("Index");
            }
            else
            {
                return View(emp);
            }
        }

        public IActionResult Details(int id)
        {
            var emp = _dataAccessLayer.GetEmployee(id);
            return View(emp);
        }

        public IActionResult Edit(int id)
        {
            var emp = _dataAccessLayer.GetEmployee(id);
            return View(emp);
        }
        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            if (ModelState.IsValid)
            {
                _dataAccessLayer.EditEmployee(emp);
                return RedirectToAction("Index");
            }
            else
            {
                return View(emp);
            }
        }
        public IActionResult Delete(int id)
        {
            var emp = _dataAccessLayer.GetEmployee(id);
            return View(emp);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _dataAccessLayer.DeleteEmployee(id);
            return RedirectToAction("Index");
        }

    }
}
