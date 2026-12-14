public class Product
{
    private readonly string _name;
    private readonly string _productId;
    private readonly decimal _pricePerUnit;
    private readonly int _quantity;

    public Product(string name, string productId, decimal pricePerUnit, int quantity)
    {
        _name = name;
        _productId = productId;
        _pricePerUnit = pricePerUnit;
        _quantity = quantity;
    }

    public decimal GetTotalCost()
    {
        return _pricePerUnit * _quantity;
    }

    public string GetPackingLabelLine()
    {
        return $"{_name} (ID: {_productId})";
    }
}