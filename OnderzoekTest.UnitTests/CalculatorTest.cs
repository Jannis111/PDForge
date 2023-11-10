using NUnit.Framework;
using OnderzoekTest;

namespace OnderzoekTest.UnitTests
{
    public class CalculatorTest
    {
        Calculator calculator;

        [SetUp]
        public void Setup()
        {
            calculator = new Calculator();
        }

        [Author("Pascal")]
        [TestCase(10, 20, 30)]
        [TestCase(20, 30, 50)]
        [TestCase(30, 40, 70)]
        public void WhenAddTwoNumbers_ThenReturnAddedValueOfTwoNumbers(int a, int b, int expected)
        {
            // Act
            var actual = calculator.Add(a, b);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        [Author("Pascal")]
        [Test]
        [Description("This test case is to test if the calculator doesn't divide by zero")]
        public void WhenDivideByZero_ThenThrowDivideByZeroException()
        {
            // Act
            // Assert
            Assert.Throws<DivideByZeroException>(() => calculator.Divide(10, 0));
        }
    }   
}