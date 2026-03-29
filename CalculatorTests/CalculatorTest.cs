using Test2_StringCalculator;

namespace CalculatorTests
{
    public class CalculatorTest
    {
        private readonly StringCalculator calculator = new StringCalculator();

        [Fact]
        public void AddingEmptyStringReturnsZero()
        {
            Assert.Equal(0, calculator.Add(""));
        }

        [Fact]
        public void AddingSingleNumberReturnsNumber()
        {
            Assert.Equal(1, calculator.Add("1"));
        }

        [Fact]
        public void AddingTwoNumbersReturnsSum()
        {
            Assert.Equal(3, calculator.Add("1,2"));
        }

        [Fact]
        public void AddingMultipleNumbersReturnsSum()
        {
            Assert.Equal(10, calculator.Add("1,2,3,4"));
        }

        [Fact]
        public void AddingNewLineDelimeterReturnsSum()
        {
            Assert.Equal(6, calculator.Add("1\n2,3"));
        }

        [Fact]
        public void AddingCustomDelimeterReturnsSum()
        {
            Assert.Equal(3, calculator.Add("//;\n1;2"));
        }

        [Fact]
        public void AddingNegativeNumberThrowsException()
        {
            var ex = Assert.Throws<Exception>(() => calculator.Add("1,-2"));
            Assert.Contains("-2", ex.Message);
        }

        [Fact]
        public void AddingMultipleNegativesThrowsExceptionWithAllValues()
        {
            var ex = Assert.Throws<Exception>(() => calculator.Add("1,-2,-3"));
            Assert.Contains("-2", ex.Message);
            Assert.Contains("-3", ex.Message);
        }
    }
}