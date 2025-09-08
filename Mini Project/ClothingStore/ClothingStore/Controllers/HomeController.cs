using Microsoft.AspNetCore.Mvc;

namespace ClothingStore.Controllers;
public class HomeController : Controller
{
    public IActionResult Index() => View();
}
