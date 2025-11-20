namespace Week4Workshop
{
    public enum DayType
    {
        Weekday,
        Weekend
    }

    public record Book(string title, string author, double price);

    public static class Task5
    {
        public static void Run()
        {
            Console.Write("Enter day: ");
            string? day = Console.ReadLine()?.ToLower();

            if (day == "friday" || day == "saturday")
                Console.WriteLine("It is: Weekend");
            else
                Console.WriteLine("It is: Weekday");

            Book b1 = new Book("Karnali Blues", "Buddhi Sagar", 550);
            Book b2 = b1 with { title = "Seto Bagh", price = 480 };

            Console.WriteLine($"Book 1: {b1}");

            var (title, author, price) = b2;
            Console.WriteLine($"Deconstructed Book 2: {title}, {author}, {price}");
        }
    }
}
