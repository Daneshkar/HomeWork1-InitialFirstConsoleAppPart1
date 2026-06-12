using System;

class Program
{
    static void Main()
    {
        int secretNumber = 7; 
        bool guessedCorrectly = false;

        while (!guessedCorrectly)
        {
            for (int attempt = 1; attempt <= 5; attempt++)
            {
                Console.Write($"Attempt {attempt}/5 - Guess the number (1-10): ");

                int guess = Convert.ToInt32(Console.ReadLine());

                if (guess == secretNumber)
                {
                    Console.WriteLine("Congratulations! You guessed the correct number.");
                    guessedCorrectly = true;
                    break;
                }
                else
                {
                    Console.WriteLine("Wrong guess!");
                }
            }

            if (!guessedCorrectly)
            {
                Console.WriteLine($"You did not guess the number in 5 attempts. The correct number was {secretNumber}.");
                break;
            }
        }
    }
}