using ClothModels;

namespace ClothRepository;

public interface IOrderProcessorRepository
{
    // Customer & Product
    bool CreateProduct(Product product);
    bool CreateCustomer(Customer customer);
    bool DeleteProduct(int productId);
    bool DeleteCustomer(int customerId);

    // Cart
    bool AddToCart(Customer customer, Product product, int quantity);
    bool RemoveFromCart(Customer customer, Product product);
    List<Product> GetAllFromCart(Customer customer);

    // Orders
    bool PlaceOrder(Customer customer, List<(Product product, int quantity)> items, string shippingAddress);
    List<(Product product, int quantity)> GetOrdersByCustomer(int customerId);

    // helpers for UI
    List<Product> ListProducts();
    Customer? GetCustomer(int id);
    Product? GetProduct(int id);
    string? GetCustomers();
}
