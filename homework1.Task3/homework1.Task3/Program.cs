namespace homework1.Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int secretnumber = 7;
            int guess = 0;
            bool correct = false;

            while (correct == false) {
                Console.WriteLine("Guess a number between 1 and 10:");

                for (int i = 1; i <= 5; i++)
                {

                    Console.WriteLine($"Enter your guess:");
                    guess = Convert.ToInt32(Console.ReadLine());

                    if (guess == secretnumber)
                    {
                        Console.WriteLine("You guessed correctly");
                        correct = true;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Wrong guess");
                    }

                    if (correct == false)
                    {
                        Console.WriteLine("Try again later");
                        break;
                    }

                }

            }
        }
    }
}
