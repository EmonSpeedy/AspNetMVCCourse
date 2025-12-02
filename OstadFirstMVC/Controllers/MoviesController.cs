using Microsoft.AspNetCore.Mvc;
using OstadFirstMVC.Models;
using System.ComponentModel;

namespace OstadFirstMVC.Controllers
{

    public class MoviesController : Controller
    {
        public IActionResult Save()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Save(Movie movie)
        {
            if (!ModelState.IsValid)
            {
                return View(movie);
            }
            return View();
        }




        public FileResult DownloadFile()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", "4.jpg");
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "image/jpg", "4.jpg");
        }


        public JsonResult GetData()
        {
            return Json(new { Name = "Sahadat", Age = 24 });
        }

        public IActionResult RedirectExample()
        {
            return Redirect("https://google.com");
        }


        public string TestAction()
        {
            return "This is a test action method.";
        }


        [Route("BanglaMovie/Index")]
        public IActionResult List()
        {
            var movie = GetMovie();
            return View(movie);
        }

        [Route("BanglaMovie/Details/{id:int}/{category}")]
        [Route("Movies/{id:int}")]
        public IActionResult Details(int id, string category)
        {
            Movie movie = GetMovie();
            return Content($"Movie Details with Id : {id} and Category : {category}");
        }

        private Movie GetMovie()
        {
            return new Movie
            {
                Id = 1,
                Name = "I Love Allah"
            };
        }
    }
}
