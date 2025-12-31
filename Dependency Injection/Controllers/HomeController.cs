using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using Dependency_Injection.Models;

namespace Dependency_Injection.Controllers;

public class HomeController : Controller
{
    private readonly Users users;

    public HomeController(Users users) //add more dependencies/model here as needed with commas.
    {
        this.users = users;
    }
    
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
    
    
    //use the id passed from client
    [HttpPost]
    public IActionResult Index(string userName)
    {
        users.Add(userName);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int userToDelete)
    {
        users.Remove(userToDelete);
        return RedirectToAction("Index");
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
}