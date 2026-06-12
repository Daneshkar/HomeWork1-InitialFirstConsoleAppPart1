namespace homework1.Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            if (n < 1) ;
            {
                Console.WriteLine("please enter a number greater than 0");
            }
            while (n < 1) ;

            int sum = 0;

            for (int i = 1; i <= n; i++)
            {
                if (i % 2 != 0)
                {
                    sum += i;
                }
            }
            Console.WriteLine($"sum of odd numbers: {sum}");
        }
    }
}
