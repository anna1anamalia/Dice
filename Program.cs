namespace Dice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                Console.Write("How many sides the dice has (from 3 to 20): ");
                int sides = int.Parse(Console.ReadLine());

                if (sides < 3 || sides > 20)
                {
                    Console.WriteLine("Error. There should be from 3 to 20 sides");
                    return;
                }

                Console.Write("How many throws do you want to do (to 10): ");
                int count = int.Parse(Console.ReadLine());

                if (count < 1 || count > 10)
                {
                    Console.WriteLine("Error: you can throw dice from 1 to 10 times");
                    return;
                }

                Random random = new Random();
                int totalSum = 0;

                Console.WriteLine("\nResults");

                for (int i = 1; i <= count; i++)
                {
                    int roll = random.Next(1, sides + 1);
                    totalSum += roll;

                    Console.WriteLine($"Throw #{i}: result {roll}");
                }

                Console.WriteLine($"The total sum is: {totalSum}");
            }
        }
    }
}
