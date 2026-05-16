using Microsoft.AspNetCore.Mvc;

namespace TokenBasedRouting.Controllers
{
    [Route("[controller]/[action]")]
    public class UserController : Controller
    {
        [Route("")]
        //[Route("[action]")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
