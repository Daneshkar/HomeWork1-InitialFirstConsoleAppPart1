using System;

class Program
{
    static void Main()
    {

        string secretWord = "سی شارپ";  
        
        string guess = "";
        int attempts = 0;
        
        Console.WriteLine("=== Word Guessing Game ===");
        Console.WriteLine(". Can you guess it?");
        Console.WriteLine("Hint: It's a programming language!");
        Console.WriteLine();
        

        while (guess != secretWord)
        {
            Console.Write("Enter your guess: ");
            guess = Console.ReadLine();
            attempts++; 
            
            

            if (guess != secretWord)
            {
                Console.WriteLine("Wrong guess! Try again.");
                Console.WriteLine();
            }
        }
        

        Console.WriteLine();
        Console.WriteLine(" Congratulations! ");
        Console.WriteLine($"You guessed the word '{secretWord}' correctly!");
        

        Console.WriteLine($"Total attempts: {attempts}");
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}