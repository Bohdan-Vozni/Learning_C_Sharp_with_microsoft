using Microsoft.AspNetCore.Mvc;
using Shop.Data;
using System.Linq;

namespace Shop.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDBContent _content;

        public DashboardController (AppDBContent content ) 
        {
            _content = content;
        }

        [HttpGet]
        public IActionResult personal_account ()
        {
            var data = _content.User.First();

            return View(data);
        }

    }
}
