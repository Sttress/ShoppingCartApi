namespace ShoppingCart.Domain;

public class BaseEntity
{
    public Guid Id { get; private set; }
    public DateTime CreatedOn { get; private set; }
    public DateTime ModifiedOn { get; private set; }

    public void GenerateId()
    {
        Id = Guid.NewGuid();
    }

    public BaseEntity()
    {
        CreatedOn = DateTime.UtcNow;
    }
}