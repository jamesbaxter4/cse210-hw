using System;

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

        Address address3 = new Address(
            "123 OKC",
            "Oklahoma City",
            "Oklahoma",
            "USA"
        );

        Lecture lecture = new Lecture(
            "Marketing Strategy",
            "Learn new marketing strategies",
            "January 2nd, 2027",
            "10:00 AM",
            address1,
            "James Baxter",
            150
        );
        
        Reception reception = new Reception(
            "Wedding Reception",
            "M & J's reception in Idaho Falls",
            "April 11th, 2027",
            "5:00 PM",
            address2,
            "rsvp@email.com"
        );

        OutdoorGathering outdoorGathering = new OutdoorGathering(
            "Closing Ward Social",
            "Join us for food and games!",
            "December 10th, 2026",
            "6:00 PM",
            address3,
            "Sunny and warm"
        );

        List<Event> events = new List<Event>();
        events.Add(lecture);
        events.Add(reception);
        events.Add(outdoorGathering);

        foreach (Event eventItem in events)
        {
            Console.WriteLine("");
            Console.WriteLine("Standard Information");
            Console.WriteLine(eventItem.GetStandardDetails());

            Console.WriteLine("");
            Console.WriteLine("Full Information");
            Console.WriteLine(eventItem.GetFullDetails());

            Console.WriteLine("");
            Console.WriteLine("Short Description");
            Console.WriteLine(eventItem.GetShortDescription());

        }

        Console.WriteLine("");
    }
}