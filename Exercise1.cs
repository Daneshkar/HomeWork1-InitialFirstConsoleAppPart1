using System;

namespace UserInputExample
{
    class Program
    {
        static void Main(string[] args)
        {
           
            Console.Write("Please enter your name: ");
            string name = Console.ReadLine();
            
            Console.Write("Please enter your age: ");
            string ageInput = Console.ReadLine();
            
            int age = int.Parse(ageInput); 
            
            Console.WriteLine($"Hello, {name}. You are {age} years old.");
            
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}