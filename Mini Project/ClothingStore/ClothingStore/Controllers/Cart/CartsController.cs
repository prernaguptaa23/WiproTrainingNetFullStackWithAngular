using ClothModels;
using ClothRepository;
using Microsoft.AspNetCore.Mvc;

namespace ClothingStore.Controllers;

public class CartController : Controller
{
    private readonly IOrderProcessorRepository _repo;
    public CartController(IOrderProcessorRepository repo) => _repo = repo;

    // For demo: pass ids in query. (Normally use login/session)
    public IActionResult ViewCart(int customerId)
    {
        ViewBag.CustomerId = customerId;
        var list = _repo.GetAllFromCart(new Customer { CustomerId = customerId });
        return View("Index", list);
    }

    public IActionResult Add(int customerId, int productId, int qty = 1)
    {
        _repo.AddToCart(new Customer { CustomerId = customerId }, new Product { ProductId = productId }, qty);
        return RedirectToAction(nameof(ViewCart), new { customerId });
    }

    public IActionResult Remove(int customerId, int productId)
    {
        _repo.RemoveFromCart(new Customer { CustomerId = customerId }, new Product { ProductId = productId });
        return RedirectToAction(nameof(ViewCart), new { customerId });
    }
}
