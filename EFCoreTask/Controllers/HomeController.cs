using EFCoreTask.DAL;
using EFCoreTask.Models;
using EFCoreTask.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EFCoreTask.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {

            List<Product> products =_context.Products.ToList();
            List<Slider> sliders = _context.Sliders.ToList();
            

            HomeVM vm = new HomeVM()
            {
                Products = products,
                Sliders = sliders
            };
            return View(vm);


        }
    }
}
