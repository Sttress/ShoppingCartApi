namespace ShoppingCart.Domain;

public class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime ModifiedOn { get; set; }
    
    public void GenerateId()
    {
        Id = Guid.NewGuid();
    }
        
    public BaseEntity()
    {
        CreatedOn = DateTime.UtcNow;
    }
}