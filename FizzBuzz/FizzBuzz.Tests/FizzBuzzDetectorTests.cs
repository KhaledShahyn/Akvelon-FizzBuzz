using Xunit;

namespace FizzBuzz.Tests
{
    public class FizzBuzzDetectorTests
    {
        [Fact]
        public void GetOverlappings_ReplaceThirdWordWithFizz()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            var result = detector.GetOverlappings("One Two Three");

            Assert.Equal("One Two Fizz", result.Output);
            Assert.Equal(1, result.FizzCount);
        }

        [Fact]
        public void GetOverlappings_ReplaceFifthWordWithBuzz()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            var result = detector.GetOverlappings("One Two Three Four Five");

            Assert.Equal("One Two Fizz Four Buzz", result.Output);
            Assert.Equal(1, result.BuzzCount);
        }

        [Fact]
        public void GetOverlappings_ReplaceFifteenthWordWithFizzBuzz()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            var result = detector.GetOverlappings(
                "One Two Three Four Five Six Seven Eight Nine Ten Eleven Twelve Thirteen Fourteen Fifteen"
            );

            Assert.Equal(1, result.FizzBuzzCount);
            Assert.Equal("FizzBuzz", result.Output.Substring(result.Output.Length - 8));
        }

        [Fact]
        public void GetOverlappings_IgnoreSpacesAndSymbolsWhenCounting()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            var result = detector.GetOverlappings("One, Two! Three.");

            Assert.Equal("One, Two! Fizz.", result.Output);
            Assert.Equal(1, result.FizzCount);
        }

        [Fact]
        public void GetOverlappings_ReturnCorrectCounts()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            var result = detector.GetOverlappings(
                "One Two Three Four Five Six Seven Eight Nine Ten Eleven Twelve Thirteen Fourteen Fifteen"
            );

            Assert.Equal(4, result.FizzCount);
            Assert.Equal(2, result.BuzzCount);
            Assert.Equal(1, result.FizzBuzzCount);
        }
    }
}
