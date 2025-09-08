using ClothModels;
using ClothRepository.Exceptions;
using Microsoft.EntityFrameworkCore;
using ClothRepository;

namespace ClothRepository;

public class OrderProcessorRepositoryImpl : IOrderProcessorRepository
{
    private readonly EcomDbContext _db;
    public OrderProcessorRepositoryImpl(EcomDbContext db) => _db = db;

    // ---------- Customer & Product ----------
    public bool CreateProduct(Product product)
    {
        _db.Products.Add(product);
        return _db.SaveChanges() > 0;
    }

    public bool CreateCustomer(Customer customer)
    {
        _db.Customers.Add(customer);
        return _db.SaveChanges() > 0;
    }

    public bool DeleteProduct(int productId)
    {
        var p = _db.Products.Find(productId) ?? throw new ProductNotFound(productId);
        _db.Products.Remove(p);
        return _db.SaveChanges() > 0;
    }

    public bool DeleteCustomer(int customerId)
    {
        var c = _db.Customers.Find(customerId) ?? throw new CustomerNotFound(customerId);
        _db.Customers.Remove(c);
        return _db.SaveChanges() > 0;
    }

    public List<Product> ListProducts() => _db.Products.AsNoTracking().ToList();
    public Customer? GetCustomer(int id) => _db.Customers.Find(id);
    public Product? GetProduct(int id) => _db.Products.Find(id);

    // ----------------- Cart -----------------
    public bool AddToCart(Customer customer, Product product, int quantity)
    {
        var c = _db.Customers.Find(customer.CustomerId) ?? throw new CustomerNotFound(customer.CustomerId);
        var p = _db.Products.Find(product.ProductId) ?? throw new ProductNotFound(product.ProductId);

        var existing = _db.Cart.SingleOrDefault(x => x.CustomerId == c.CustomerId && x.ProductId == p.ProductId);
        if (existing is null)
            _db.Cart.Add(new Cart { CustomerId = c.CustomerId, ProductId = p.ProductId, Quantity = quantity });
        else
            existing.Quantity += quantity;

        return _db.SaveChanges() > 0;
    }

    public bool RemoveFromCart(Customer customer, Product product)
    {
        var item = _db.Cart.SingleOrDefault(x => x.CustomerId == customer.CustomerId && x.ProductId == product.ProductId);
        if (item is null) return false;
        _db.Cart.Remove(item);
        return _db.SaveChanges() > 0;
    }

    public List<Product> GetAllFromCart(Customer customer)
    {
        var ids = _db.Cart.Where(ci => ci.CustomerId == customer.CustomerId).Select(ci => ci.ProductId);
        return _db.Products.Where(p => ids.Contains(p.ProductId)).AsNoTracking().ToList();
    }

    // ---------------- Orders ----------------
    public bool PlaceOrder(Customer customer, List<(Product product, int quantity)> items, string shippingAddress)
    {
        var cust = _db.Customers.Find(customer.CustomerId) ?? throw new CustomerNotFound(customer.CustomerId);

        // validate products and stock
        var map = new List<(Product prod, int qty)>();
        foreach (var (prod, qty) in items)
        {
            var p = _db.Products.Find(prod.ProductId) ?? throw new ProductNotFound(prod.ProductId);
            if (p.StockQuantity < qty) throw new InvalidOperationException($"Insufficient stock: {p.Name}");
            map.Add((p, qty));
        }

        using var tx = _db.Database.BeginTransaction();
        try
        {
            var order = new Order
            {
                CustomerId = cust.CustomerId,
                ShippingAddress = shippingAddress,
                OrderDate = DateTime.UtcNow,
                TotalPrice = map.Sum(m => m.prod.Price * m.qty)
            };
            _db.Orders.Add(order);
            _db.SaveChanges();

            foreach (var (p, q) in map)
            {
                _db.OrderItems.Add(new OrderItem { OrderId = order.OrderId, ProductId = p.ProductId, Quantity = q });
                p.StockQuantity -= q;
            }

            // clear those products from cart
            var toClear = _db.Cart.Where(ci => ci.CustomerId == cust.CustomerId &&
                                               map.Select(m => m.prod.ProductId).Contains(ci.ProductId));
            _db.Cart.RemoveRange(toClear);

            _db.SaveChanges();
            tx.Commit();
            return true;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<(Product product, int quantity)> GetOrdersByCustomer(int customerId)
    {
        if (!_db.Customers.Any(c => c.CustomerId == customerId)) throw new CustomerNotFound(customerId);

        var q = from oi in _db.OrderItems.Include(oi => oi.Product)
                join o in _db.Orders on oi.OrderId equals o.OrderId
                where o.CustomerId == customerId
                select new { Product = oi.Product!, oi.Quantity };

        return q.AsEnumerable().Select(x => (x.Product, x.Quantity)).ToList();
    }

    
}
