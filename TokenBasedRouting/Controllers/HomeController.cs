using Microsoft.AspNetCore.Mvc;

namespace TokenBasedRouting.Controllers
{
    [Route("[controller]/[action]")]
    public class HomeController : Controller
    {
        [Route("")]
        //[Route("[action]")]
        [Route("~/")]
        public IActionResult Index()
        {
            return View();
        }
        //[Route("[action]")]
        public IActionResult About()
        {
            return View();
        }
        //[Route("[action]/{id}")]
        [Route("{id}")]
        public int Id(int id)
        {
            return id;
        }
    }
}
