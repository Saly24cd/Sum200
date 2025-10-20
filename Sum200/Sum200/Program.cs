using static System.Console; 
namespace Sum200
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int total = 0;

            for (int i = 1; i <= 200; i++)
            {
                if (i == 100)
                {
                    WriteLine("Halfway through...");
                    WriteLine(" after {0} numbers, the sum is {1}", i, total);
                }
                total += i;
            }

            WriteLine("The sum of the integers 1 through 200 is {0}", total);
        }
    }
}
