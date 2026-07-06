namespace ShoppingCart.Domain.Products;

public sealed class Product : BaseEntity
{
    public Product(string name, decimal price, int quantity)
    {
        GenerateId();
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public int Quantity { get; private set; }
    
    public static Product Create(string name, decimal price, int quantity) 
    =>new Product(name, price, quantity);
    
    public bool HasStock(int quantityRequired) => Quantity >= quantityRequired;

    public void DecreaseStock(int quantity)
    {
        if (!HasStock(quantity))
        {
            throw new InvalidOperationException($"Estoque insuficiente para o produto '{Name}'.");
        }

        Quantity -= quantity;
    }
}