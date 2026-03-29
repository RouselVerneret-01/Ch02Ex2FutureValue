using Microsoft.AspNetCore.Mvc;
using Ch02Ex2FutureValue.Models;

namespace Ch02Ex2FutureValue.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new FutureValueModel());
        }

        [HttpPost]
        public IActionResult Index(FutureValueModel model)
        {
            if (ModelState.IsValid)
            {
                model.CalculateFutureValue();
            }
            return View(model);
        }
    }
}