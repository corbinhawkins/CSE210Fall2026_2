using System;
using System.Globalization;

public class Program
{
    public static void Main()
    {
        Address usAddress = new Address("14 Maple Lane", "Boise", "Idaho", "USA");
        Order usOrder = new Order(new Customer("Alex Morgan", usAddress));
        usOrder.AddProduct(new Product("Servo motor", "SM-01", 12.50m, 2));
        usOrder.AddProduct(new Product("Jumper wire set", "JW-02", 4.00m, 3));

        Address canadaAddress = new Address("27 Cedar Road", "Calgary", "Alberta", "Canada");
        Order canadaOrder = new Order(new Customer("Sam Lee", canadaAddress));
        canadaOrder.AddProduct(new Product("Breadboard", "BB-03", 6.00m, 2));
        canadaOrder.AddProduct(new Product("LED pack", "LP-04", 3.50m, 4));
        canadaOrder.AddProduct(new Product("Light sensor", "LS-05", 5.25m, 1));

        DisplayOrder(usOrder);
        DisplayOrder(canadaOrder);
    }

    private static void DisplayOrder(Order order)
    {
        Console.WriteLine("Packing label");
        Console.WriteLine(order.GetPackingLabel());
        Console.WriteLine("Shipping label");
        Console.WriteLine(order.GetShippingLabel());

        string total = order.GetTotalPrice().ToString("C2", CultureInfo.GetCultureInfo("en-US"));
        Console.WriteLine($"Order total: {total}");
        Console.WriteLine();
    }
}