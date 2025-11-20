namespace Week4Workshop
{
    public class Student
    {
        public string Name;
        public int Age;
        public string Address;

        public static string College = "International Institute of Computing (IIC)";
    }

    public static class Task1
    {
        public static void Run()
        {
            Student s1 = new Student();
            s1.Name = "Ram";
            s1.Age = 20;
            s1.Address = "Biratnagar";

            Student s2 = new Student();
            s2.Name = "Sita";
            s2.Age = 21;
            s2.Address = "Itahari";

            Console.WriteLine("---- Student 1 ----");
            Console.WriteLine($"{s1.Name}, {s1.Age}, {s1.Address}");

            Console.WriteLine("---- Student 2 ----");
            Console.WriteLine($"{s2.Name}, {s2.Age}, {s2.Address}");

            Console.WriteLine($"College (Static): {Student.College}");
        }
    }
}
