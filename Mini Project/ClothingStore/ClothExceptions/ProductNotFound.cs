namespace ClothRepository.Exceptions;

public class ProductNotFound : Exception
{
    public ProductNotFound(int id) : base($"Product with id {id} not found.") { }
}
