using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();
        
        Console.Write("Enter your age: ");
        string ageString = Console.ReadLine();
        
        int age = Convert.ToInt32(ageString);
        
        Console.WriteLine($"Hello, {name}. You are {age} years old.");
    }
}