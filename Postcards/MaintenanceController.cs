using Microsoft.AspNetCore.Mvc;

namespace Postcards
{
    public class MaintenanceController : Controller
    {
        [Route("maintenance")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
