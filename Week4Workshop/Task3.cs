namespace Week4Workshop
{
    public class ParameterDemo
    {
        public void Increase(ref int number)
        {
            number += 10;
        }

        public void GetFullName(out string fullname)
        {
            fullname = "Sangeet Ghimiree";
        }

        public int SumAll(params int[] numbers)
        {
            return numbers.Sum();
        }
    }

    public static class Task3
    {
        public static void Run()
        {
            ParameterDemo pd = new ParameterDemo();

            int value = 20;
            pd.Increase(ref value);
            Console.WriteLine("After Increase: " + value);

            pd.GetFullName(out string fullName);
            Console.WriteLine("Full Name: " + fullName);

            Console.WriteLine("SumAll: " + pd.SumAll(1, 2, 3, 4, 5));
        }
    }
}
