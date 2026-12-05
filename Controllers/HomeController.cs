using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AccessibleFormDemo.Models;

namespace AccessibleFormDemo.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpGet]
    public IActionResult Before() => View(new ContactForm());

    [HttpPost]
    public IActionResult Before(ContactForm model)
    {
        if (!ModelState.IsValid) return View(model);
        return RedirectToAction(nameof(Before));
    }

    [HttpGet]
    public IActionResult After() => View(new ContactForm());

    [HttpPost]
    public IActionResult After(ContactForm model)
    {
        if (!ModelState.IsValid) return View(model);
        return RedirectToAction(nameof(After));
    }
}
