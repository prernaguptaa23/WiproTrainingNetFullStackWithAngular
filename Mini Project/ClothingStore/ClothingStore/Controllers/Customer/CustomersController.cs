using ClothModels;
using ClothRepository;
using Microsoft.AspNetCore.Mvc;

public class CustomersController : Controller
{
    private readonly IOrderProcessorRepository _repo;
    public CustomersController(IOrderProcessorRepository repo) => _repo = repo;

    // Show customer list
    //public IActionResult Index()
    //{
    //    var customers = _repo.GetCustomers(); // get all customers
    //    return View(customers); // looks for Views/Customers/Index.cshtml
    //}

    // Register Customer (POST only)
    [HttpPost]
    public IActionResult Register(Customer c)
    {
        if (!ModelState.IsValid)
            return RedirectToAction(nameof(Index)); // if invalid, go back to Index

        _repo.CreateCustomer(c);
        TempData["msg"] = "Customer registered successfully!";
        return RedirectToAction(nameof(Index)); // after saving → go to Index
    }
}
