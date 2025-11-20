namespace Week4Workshop
{
    public class Calculator
    {
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }

    public static class Task2
    {
        public static void Run()
        {
            Calculator calc = new Calculator();

            calc.PrintWelcome();
            Console.WriteLine("Addition: " + calc.Add(5, 10));
            Console.WriteLine("Multiplication: " + calc.Multiply(5));
        }
    }
}
