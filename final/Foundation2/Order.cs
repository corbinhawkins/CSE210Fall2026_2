using System.Collections.Generic;

public class Order
{
    private readonly Customer _customer;
    private readonly List<Product> _products = new List<Product>();

    public Order(Customer customer)
    {
        _customer = customer;
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public decimal GetTotalPrice()
    {
        decimal subtotal = 0m;
        foreach (Product product in _products)
        {
            subtotal += product.GetTotalCost();
        }

        decimal shipping = _customer.LivesInUSA() ? 5m : 35m;
        return subtotal + shipping;
    }

    public string GetPackingLabel()
    {
        List<string> lines = new List<string>();
        foreach (Product product in _products)
        {
            lines.Add(product.GetPackingLabelLine());
        }
        return string.Join("\n", lines);
    }

    public string GetShippingLabel()
    {
        return _customer.GetMailingAddress();
    }
}