using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;    // brukes for å sende parameterinformasjon fra URL til controller

namespace MvcMovie.Controllers;

public class HelloWorldController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
    public IActionResult Welcome(string name, int numTimes = 1)
    {
        ViewData["Message"] = "Hello " + name;
        ViewData["NumTimes"] = numTimes;
        return View();
    }
}
