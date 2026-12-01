using FizzBuzz;
using System;

namespace FizzBuzz
{
    class Program
    {
        static void Main(string[] args)
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            FizzBuzzDetector result = detector.GetOverlappings(
                "Mary had a little lamb"
            );

            Console.WriteLine("Output:");
            Console.WriteLine(result.Output);

            Console.WriteLine("Fizz Count: " + result.FizzCount);
            Console.WriteLine("Buzz Count: " + result.BuzzCount);
            Console.WriteLine("FizzBuzz Count: " + result.FizzBuzzCount);
        }
    }
}
