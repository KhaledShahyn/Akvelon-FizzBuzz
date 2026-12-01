using System;

namespace FizzBuzz
{
    public class FizzBuzzDetector
    {
        public string Output { get; set; }

        public int FizzCount { get; set; }

        public int BuzzCount { get; set; }

        public int FizzBuzzCount { get; set; }

        public FizzBuzzDetector()
        {
            Output = "";
            FizzCount = 0;
            BuzzCount = 0;
            FizzBuzzCount = 0;
        }

        public FizzBuzzDetector GetOverlappings(string input)
        {
            string result = "";
            string word = "";

            int wordCount = 0;

            FizzCount = 0;
            BuzzCount = 0;
            FizzBuzzCount = 0;

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                if (char.IsLetterOrDigit(c))
                {
                    word += c;
                }
                else
                {
                    if (word != "")
                    {
                        wordCount++;

                        if (wordCount % 15 == 0)
                        {
                            result += "FizzBuzz";
                            FizzBuzzCount++;
                        }
                        else if (wordCount % 3 == 0)
                        {
                            result += "Fizz";
                            FizzCount++;
                        }
                        else if (wordCount % 5 == 0)
                        {
                            result += "Buzz";
                            BuzzCount++;
                        }
                        else
                        {
                            result += word;
                        }

                        word = "";
                    }

                    result += c;
                }
            }

            if (word != "")
            {
                wordCount++;

                if (wordCount % 15 == 0)
                {
                    result += "FizzBuzz";
                    FizzBuzzCount++;
                }
                else if (wordCount % 3 == 0)
                {
                    result += "Fizz";
                    FizzCount++;
                }
                else if (wordCount % 5 == 0)
                {
                    result += "Buzz";
                    BuzzCount++;
                }
                else
                {
                    result += word;
                }
            }

            Output = result;

            return this;
        }
    }
}
