using System;

class Program
{
    static void Main()
    {
        int n;

        do
        {
            Console.Write("Enter a positive integer: ");
            n = Convert.ToInt32(Console.ReadLine());

            if (n < 1)
            {
                Console.WriteLine("Invalid input! Please enter a number greater than 0.");
            }

        } while (n < 1);

        int sum = 0;

        for (int i = 1; i <= n; i++)
        {
            if (i % 2 != 0)
            {
                sum += i;
            }
        }

        Console.WriteLine($"Sum of odd numbers from 1 to {n} is: {sum}");
    }
}