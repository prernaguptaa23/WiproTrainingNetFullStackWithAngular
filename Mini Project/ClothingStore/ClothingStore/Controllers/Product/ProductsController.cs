using ClothModels;
using ClothRepository;
using Microsoft.AspNetCore.Mvc;

namespace ClothingStore.Controllers;

public class ProductsController : Controller
{
    private readonly IOrderProcessorRepository _repo;
    public ProductsController(IOrderProcessorRepository repo) => _repo = repo;

    public IActionResult Index() => View(_repo.ListProducts());

    [HttpGet]
    public IActionResult Create() => View(new Product());

    [HttpPost]
    public IActionResult Create(Product p)
    {
        if (!ModelState.IsValid) return View(p);
        _repo.CreateProduct(p);
        TempData["msg"] = "Product created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        _repo.DeleteProduct(id);
        TempData["msg"] = "Product deleted.";
        return RedirectToAction(nameof(Index));
    }
}
