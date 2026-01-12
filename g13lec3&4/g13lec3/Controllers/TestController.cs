using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace g13lec3.Controllers
{
    public class TestController : Controller
    {
        // GET: TestController
        public ActionResult Index()
        {
            return View();
        }

        public IActionResult GetData()
        {
            string data = "Our data";
            string data2 = "222222";
            ViewData["data"] = data;
            ViewBag.data2 = data2;    
            return View("GetDate");
        }
      
    }
}
