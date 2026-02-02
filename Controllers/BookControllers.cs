using Microsoft.AspNetCore.Mvc;
using MainTest1.Models;
using BLL.Service;
using Domain.Models;

namespace MainTest1.Controllers
{
    public class BookController : Controller
    {
        private readonly BookService _service;
        private readonly UserService _userService;

        public BookController(BookService service, UserService userService)
        {
            _service = service;
            _userService = userService;
        }

        public IActionResult Index()
        { 
            var result = _service.GetAllBooks();
            return View(result); 
        } 
        public IActionResult Details(int id) => View(_service.GetBookbyId(id));

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Book book)
        {
            _service.AddBook(book);
            return RedirectToAction(nameof(Index));
        }



        [HttpPost]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                _service.DeleteBook(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
