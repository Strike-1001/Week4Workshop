namespace Week4Workshop
{
    public static class Task6
    {
        public static void Run()
        {
            Console.Write("Enter marks: ");
            int.TryParse(Console.ReadLine(), out int marks);

            Console.Write("Enter total: ");
            int.TryParse(Console.ReadLine(), out int total);

            // breakpoint 1 here

            double percentage = (double)marks / total * 100; // FIXED: cast to double

            // breakpoint 2 here

            Console.WriteLine($"Percentage: {percentage}%");
        }
    }
}
