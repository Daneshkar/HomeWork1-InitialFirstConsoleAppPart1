namespace homework1.Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your name:");
            string name = Console.ReadLine();

            Console.WriteLine("Enter your age:");
            string ageInput = Console.ReadLine();

            int age = Convert.ToInt32(ageInput);
            Console.WriteLine($"Hello,{name}.You are {age} years old.");
        }
    }
}
