/*
 * CalculatorTests.cs
 *
 * NUnit test suite for the Calculator class.
 *
 * Key NUnit attributes used:
 *   [TestFixture] — marks this class as containing NUnit tests
 *   [SetUp]       — runs before EACH test to create a fresh Calculator instance
 *   [Test]        — marks a method as a single test case
 *   [TestCase]    — runs the same test with multiple sets of input values
 *   [TearDown]    — runs after each test (used here for cleanup/logging)
 */

using NUnit.Framework;
using CalculatorApp;

namespace CalculatorApp.Tests
{
    /// <summary>
    /// Unit tests for the Calculator class.
    /// Each test validates one specific behaviour and is fully independent.
    /// </summary>
    [TestFixture]
    public class CalculatorTests
    {
        // The Calculator instance shared across all tests in this fixture.
        // Re-created fresh before every single test by [SetUp].
        private Calculator _calculator;

        // -------------------------------------------------------------------
        // [SetUp] — Runs BEFORE every [Test] method.
        // Creates a new Calculator so tests never share state.
        // -------------------------------------------------------------------
        [SetUp]
        public void SetUp()
        {
            _calculator = new Calculator();
        }

        // -------------------------------------------------------------------
        // [TearDown] — Runs AFTER every [Test] method.
        // Useful for cleanup or logging; not strictly needed here.
        // -------------------------------------------------------------------
        [TearDown]
        public void TearDown()
        {
            // Nothing to clean up for an in-memory calculator,
            // but this demonstrates the [TearDown] attribute.
            _calculator = null!;
        }

        // ===================================================================
        // ADD TESTS
        // ===================================================================

        /// <summary>Basic addition of two positive integers.</summary>
        [Test]
        public void Add_TwoPositiveNumbers_ReturnsCorrectSum()
        {
            int result = _calculator.Add(5, 3);
            Assert.That(result, Is.EqualTo(8), "Add(5, 3) should return 8.");
        }

        /// <summary>Adding a negative number behaves like subtraction.</summary>
        [Test]
        public void Add_PositiveAndNegativeNumber_ReturnsCorrectSum()
        {
            int result = _calculator.Add(10, -4);
            Assert.That(result, Is.EqualTo(6), "Add(10, -4) should return 6.");
        }

        /// <summary>Adding two negative numbers should give a negative result.</summary>
        [Test]
        public void Add_TwoNegativeNumbers_ReturnsNegativeSum()
        {
            int result = _calculator.Add(-5, -3);
            Assert.That(result, Is.EqualTo(-8), "Add(-5, -3) should return -8.");
        }

        /// <summary>Adding zero to any number should return that number unchanged.</summary>
        [Test]
        public void Add_WithZero_ReturnsOriginalNumber()
        {
            int result = _calculator.Add(7, 0);
            Assert.That(result, Is.EqualTo(7), "Add(7, 0) should return 7.");
        }

        /// <summary>
        /// [TestCase] runs Add_MultipleInputs with several sets of values
        /// without writing a separate test method for each.
        /// Format: (a, b, expectedResult)
        /// </summary>
        [TestCase(0,   0,   0)]
        [TestCase(100, 200, 300)]
        [TestCase(-10, 10,  0)]
        [TestCase(int.MaxValue - 1, 1, int.MaxValue)]
        public void Add_VariousInputs_ReturnsExpectedSum(int a, int b, int expected)
        {
            int result = _calculator.Add(a, b);
            Assert.That(result, Is.EqualTo(expected),
                $"Add({a}, {b}) should return {expected}.");
        }

        // ===================================================================
        // SUBTRACT TESTS
        // ===================================================================

        /// <summary>Basic subtraction of two positive integers.</summary>
        [Test]
        public void Subtract_TwoPositiveNumbers_ReturnsCorrectDifference()
        {
            int result = _calculator.Subtract(10, 4);
            Assert.That(result, Is.EqualTo(6), "Subtract(10, 4) should return 6.");
        }

        /// <summary>Subtracting a larger number from a smaller one gives a negative result.</summary>
        [Test]
        public void Subtract_LargerFromSmaller_ReturnsNegativeResult()
        {
            int result = _calculator.Subtract(3, 8);
            Assert.That(result, Is.EqualTo(-5), "Subtract(3, 8) should return -5.");
        }

        /// <summary>Subtracting zero from a number should return the number unchanged.</summary>
        [Test]
        public void Subtract_WithZero_ReturnsOriginalNumber()
        {
            int result = _calculator.Subtract(9, 0);
            Assert.That(result, Is.EqualTo(9), "Subtract(9, 0) should return 9.");
        }

        /// <summary>Subtracting a number from itself should always return zero.</summary>
        [Test]
        public void Subtract_SameNumbers_ReturnsZero()
        {
            int result = _calculator.Subtract(15, 15);
            Assert.That(result, Is.EqualTo(0), "Subtract(15, 15) should return 0.");
        }

        [TestCase(5,   3,   2)]
        [TestCase(-5,  -3,  -2)]
        [TestCase(0,   10,  -10)]
        [TestCase(100, 50,  50)]
        public void Subtract_VariousInputs_ReturnsExpectedDifference(int a, int b, int expected)
        {
            int result = _calculator.Subtract(a, b);
            Assert.That(result, Is.EqualTo(expected),
                $"Subtract({a}, {b}) should return {expected}.");
        }

        // ===================================================================
        // MULTIPLY TESTS
        // ===================================================================

        /// <summary>Basic multiplication of two positive integers.</summary>
        [Test]
        public void Multiply_TwoPositiveNumbers_ReturnsCorrectProduct()
        {
            int result = _calculator.Multiply(5, 3);
            Assert.That(result, Is.EqualTo(15), "Multiply(5, 3) should return 15.");
        }

        /// <summary>Multiplying by zero should always return zero.</summary>
        [Test]
        public void Multiply_ByZero_ReturnsZero()
        {
            int result = _calculator.Multiply(99, 0);
            Assert.That(result, Is.EqualTo(0), "Multiply(99, 0) should return 0.");
        }

        /// <summary>Multiplying by one should return the original number (identity property).</summary>
        [Test]
        public void Multiply_ByOne_ReturnsOriginalNumber()
        {
            int result = _calculator.Multiply(42, 1);
            Assert.That(result, Is.EqualTo(42), "Multiply(42, 1) should return 42.");
        }

        /// <summary>Multiplying two negative numbers should produce a positive product.</summary>
        [Test]
        public void Multiply_TwoNegativeNumbers_ReturnsPositiveProduct()
        {
            int result = _calculator.Multiply(-4, -3);
            Assert.That(result, Is.EqualTo(12), "Multiply(-4, -3) should return 12.");
        }

        /// <summary>Multiplying a positive and a negative number should give a negative product.</summary>
        [Test]
        public void Multiply_PositiveAndNegative_ReturnsNegativeProduct()
        {
            int result = _calculator.Multiply(6, -3);
            Assert.That(result, Is.EqualTo(-18), "Multiply(6, -3) should return -18.");
        }

        [TestCase(2,   10,  20)]
        [TestCase(-5,  4,   -20)]
        [TestCase(0,   1000, 0)]
        [TestCase(7,   7,   49)]
        public void Multiply_VariousInputs_ReturnsExpectedProduct(int a, int b, int expected)
        {
            int result = _calculator.Multiply(a, b);
            Assert.That(result, Is.EqualTo(expected),
                $"Multiply({a}, {b}) should return {expected}.");
        }

        // ===================================================================
        // DIVIDE TESTS
        // ===================================================================

        /// <summary>Basic division returning a whole number result.</summary>
        [Test]
        public void Divide_TwoPositiveNumbers_ReturnsCorrectQuotient()
        {
            double result = _calculator.Divide(6, 3);
            Assert.That(result, Is.EqualTo(2.0), "Divide(6, 3) should return 2.0.");
        }

        /// <summary>Division that results in a decimal value should preserve precision.</summary>
        [Test]
        public void Divide_NonEvenDivision_ReturnsDecimalResult()
        {
            double result = _calculator.Divide(5, 2);
            Assert.That(result, Is.EqualTo(2.5), "Divide(5, 2) should return 2.5.");
        }

        /// <summary>Dividing zero by any non-zero number should return zero.</summary>
        [Test]
        public void Divide_ZeroDividend_ReturnsZero()
        {
            double result = _calculator.Divide(0, 5);
            Assert.That(result, Is.EqualTo(0.0), "Divide(0, 5) should return 0.0.");
        }

        /// <summary>Dividing a negative number by a positive should give a negative result.</summary>
        [Test]
        public void Divide_NegativeByPositive_ReturnsNegativeResult()
        {
            double result = _calculator.Divide(-9, 3);
            Assert.That(result, Is.EqualTo(-3.0), "Divide(-9, 3) should return -3.0.");
        }

        /// <summary>Dividing a number by itself should always return 1.</summary>
        [Test]
        public void Divide_NumberByItself_ReturnsOne()
        {
            double result = _calculator.Divide(7, 7);
            Assert.That(result, Is.EqualTo(1.0), "Divide(7, 7) should return 1.0.");
        }

        // -------------------------------------------------------------------
        // EDGE CASE — Division by Zero
        //
        // Assert.Throws<T> verifies that calling Divide(5, 0) throws a
        // DivideByZeroException. If no exception is thrown, the test FAILS.
        // -------------------------------------------------------------------

        /// <summary>
        /// Dividing by zero must throw a DivideByZeroException.
        /// This is the most critical edge case for the Divide method.
        /// </summary>
        [Test]
        public void Divide_ByZero_ThrowsDivideByZeroException()
        {
            // Assert.Throws captures the exception so we can also check its message
            var ex = Assert.Throws<DivideByZeroException>(
                () => _calculator.Divide(5, 0),
                "Divide(5, 0) must throw DivideByZeroException."
            );

            // Also verify the exception carries the correct message
            Assert.That(ex!.Message, Is.EqualTo("Division by zero is not allowed."),
                "Exception message should say 'Division by zero is not allowed.'");
        }

        /// <summary>Dividing a negative number by zero should also throw.</summary>
        [Test]
        public void Divide_NegativeByZero_ThrowsDivideByZeroException()
        {
            Assert.Throws<DivideByZeroException>(
                () => _calculator.Divide(-10, 0),
                "Divide(-10, 0) must throw DivideByZeroException."
            );
        }

        [TestCase(10,  2,   5.0)]
        [TestCase(9,   3,   3.0)]
        [TestCase(7,   2,   3.5)]
        [TestCase(-8,  -4,  2.0)]
        [TestCase(100, 4,   25.0)]
        public void Divide_VariousInputs_ReturnsExpectedQuotient(int a, int b, double expected)
        {
            double result = _calculator.Divide(a, b);
            Assert.That(result, Is.EqualTo(expected),
                $"Divide({a}, {b}) should return {expected}.");
        }
    }
}
