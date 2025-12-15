using Microsoft.AspNetCore.Mvc;

namespace MYProfileWebsite.Controllers   
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult About() => View();
        public IActionResult CV() => View();
        public IActionResult Projects() => View();
        public IActionResult Certifications() => View();
        public IActionResult Contact() => View();
    }
}


