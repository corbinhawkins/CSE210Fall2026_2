using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        List<Event> events = new List<Event>
        {
            new Lecture("Inside an Electric Motor", "See how a motor turns current into motion.",
                "June 7, 2027", "2:00 PM", new Address("20 College Ave", "Rexburg", "ID", "USA"),
                "Dr. Maya Chen", 60),
            new Reception("Student Design Night", "Meet the students behind this year's prototypes.",
                "June 8, 2027", "6:00 PM", new Address("12 Main St", "Rexburg", "ID", "USA"),
                "design@example.org"),
            new OutdoorGathering("Solar Car Rally", "Watch model solar cars race at the park.",
                "June 9, 2027", "11:00 AM", new Address("40 Park Rd", "Rexburg", "ID", "USA"),
                "Sunny with a light breeze.")
        };

        foreach (Event plannedEvent in events)
        {
            Console.WriteLine("STANDARD DETAILS");
            Console.WriteLine(plannedEvent.GetStandardDetails());
            Console.WriteLine("\nFULL DETAILS");
            Console.WriteLine(plannedEvent.GetFullDetails());
            Console.WriteLine("\nSHORT DESCRIPTION");
            Console.WriteLine(plannedEvent.GetShortDescription());
            Console.WriteLine();
        }
    }
}