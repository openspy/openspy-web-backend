using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CoreWeb.Controllers
{
    public class DefaultController : Controller
    {
        [Route("/")]
        [HttpGet]
        public IActionResult DefaultRoute() {
            return Ok();
        }
    }
}