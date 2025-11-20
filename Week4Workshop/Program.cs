using System;
using System.Threading.Tasks;

namespace Week4Workshop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== TASK 1 ===");
            Task1.Run();

            Console.WriteLine("\n=== TASK 2 ===");
            Task2.Run();

            Console.WriteLine("\n=== TASK 3 ===");
            Task3.Run();

            Console.WriteLine("\n=== TASK 4 ===");
            Task4.Run();

            Console.WriteLine("\n=== TASK 5 ===");
            Task5.Run();

            Console.WriteLine("\n=== TASK 6 ===");
            Task6.Run();

            Console.WriteLine("\nAll tasks finished. Press any key to exit...");
            Console.ReadKey();
        }
    }
}
