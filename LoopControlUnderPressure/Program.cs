
using System;
namespace LoopControlUnderPressure
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("This is number looping game");
           
            int count = 0;
            int sum = 0;
            int highVal = 0;
            int lowVal = 0;

            while (true)
            {
                Console.WriteLine("Enter a number");
                string  number = Console.ReadLine();
                if (number.Length == 0)
                {
                    Console.WriteLine("Number cannot be null");
                }
                if (!int.TryParse(number, out int num))
                {
                    continue;

                }
                if(num == -1)
                {
                    break;
                }
                count++;
                if (count == 1)
                {
                    highVal = num;
                    lowVal = num;
                }
                sum += num;
                highVal = (num >highVal) ? num : highVal;
                lowVal = (num <lowVal) ? num : lowVal;


            }
            Console.WriteLine("Count: " + count);
            Console.WriteLine("Sum: " + sum);
            Console.WriteLine("High Value: " + highVal);
            Console.WriteLine("Low Value: " + lowVal);
        }
    }
}
