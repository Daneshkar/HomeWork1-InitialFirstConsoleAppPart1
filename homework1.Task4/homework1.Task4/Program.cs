namespace homework1.Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string secretword = "csharp";
            string guess = "";
            int attemps = 0;

            Console.WriteLine("guess the secret word: ");
            guess = Console.ReadLine();
            attemps++;

            while (guess != secretword) 
            {
                Console.WriteLine("wrong guess ! try again");
                Console.WriteLine("guess the secret word: ");
                guess = Console.ReadLine();
                attemps++;
           
            }

            Console.WriteLine("you guesse the word correctly");
        }
    }
}
