using System;
using System.Runtime.InteropServices.Marshalling;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address(
            "123 Main Street",
            "Rexbrug",
            "Idaho",
            "USA"
        );

        Address address2 = new Address(
            "123 Sideroad",
            "Spokane",
            "Washington",
            "USA"
        );

        Customer customer1 = new Customer("James Baxter", address1);
        Customer customer2 = new Customer("Jon Baxter", address2);

        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Keyboard", "K1234", 59.99, 1));
        order1.AddProduct(new Product("GPU", "G5090", 15999.99, 1));
        order1.AddProduct(new Product("RAM", "R321", 499.99, 2));

        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("AirFilter", "AF12", 25.99, 1));
        order2.AddProduct(new Product("Battery", "B993", 79.99, 1));
        order2.AddProduct(new Product("Headlights", "HD21", 149.09, 2));

        Console.WriteLine("");

        Console.WriteLine("Order 1");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order1.GetTotalCost():F2}");

        Console.WriteLine("");
        Console.WriteLine("");

        Console.WriteLine("--------------------");
        Console.WriteLine("Order 2");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order2.GetTotalCost():F2}");

        Console.WriteLine("");

    }
}