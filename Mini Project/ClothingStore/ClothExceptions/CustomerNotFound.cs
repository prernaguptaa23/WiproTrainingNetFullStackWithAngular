namespace ClothRepository.Exceptions;

public class CustomerNotFound : Exception
{
    public CustomerNotFound(int id) : base($"Customer with id {id} not found.") { }
}
