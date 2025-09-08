namespace ClothRepository.Exceptions;

public class OrderNotFound : Exception
{
    public OrderNotFound(int id) : base($"Order with id {id} not found.") { }
}
