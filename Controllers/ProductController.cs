using connect_Database.Models;
using Microsoft.AspNetCore.Mvc;

namespace connect_Database.Controllers
{
    public class ProductController : Controller
    {
        private readonly MyDbContext _context;


        public ProductController(MyDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var product = _context.Products.ToList();
            return View(product);

       
            
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product product)
        {
            return View();
        }
    }
}
