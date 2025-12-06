using System.Diagnostics;
using bookStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace bookStore.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<Book> book = new List<Book>
            {
                new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald" },
                new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee" },
                new Book { Id = 3, Title = "1984", Author = "George Orwell" }
            };
            return View(book);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
