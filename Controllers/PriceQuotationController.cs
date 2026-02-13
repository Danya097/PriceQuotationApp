using Microsoft.AspNetCore.Mvc;
using PriceQuotationApp.Models;

namespace PriceQuotationApp.Controllers
{
    public class PriceQuotationController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new PriceQuotation());
        }

        [HttpPost]
        public IActionResult Index(PriceQuotation model, string submit)
        {
            if (submit == "clear")
            {
                ModelState.Clear();
                return View(new PriceQuotation());
            }

            if (ModelState.IsValid)
            {
                return View(model);
            }

            return View(model);
        }
    }
}
