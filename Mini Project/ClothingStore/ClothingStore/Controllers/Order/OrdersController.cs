using ClothModels;
using ClothRepository;
using Microsoft.AspNetCore.Mvc;

namespace ClothingStore.Controllers;

public class OrdersController : Controller
{
    private readonly IOrderProcessorRepository _repo;
    public OrdersController(IOrderProcessorRepository repo) => _repo = repo;

    [HttpPost]
    public IActionResult Place(int customerId, string shippingAddress)
    {
        var products = _repo.GetAllFromCart(new Customer { CustomerId = customerId });
        var items = products.Select(p => (p, 1)).ToList(); // demo: qty=1 (extend to read CartItem.Quantity)
        _repo.PlaceOrder(new Customer { CustomerId = customerId }, items, shippingAddress);
        TempData["msg"] = "Order placed.";
        return RedirectToAction(nameof(ByCustomer), new { customerId });
    }

    public IActionResult ByCustomer(int customerId)
    {
        ViewBag.CustomerId = customerId;
        var items = _repo.GetOrdersByCustomer(customerId);
        return View("Index", items);
    }
}
