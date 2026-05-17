using connect_Database.Models;
using Microsoft.AspNetCore.Mvc;

namespace connect_Database.Controllers
{
    public class CategoryController : Controller

    {
        private readonly MyDbContext _context;


        public CategoryController(MyDbContext context)
        {

            _context = context;
        }
        public IActionResult Index()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
            
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Category category)
        {
            return View();
        }
    }
}
