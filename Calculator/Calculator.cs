/*
 * Calculator.cs
 *
 * A simple calculator class implementing the four basic arithmetic operations.
 * Each method is designed to be easily testable with NUnit.
 */

namespace CalculatorApp
{
    /// <summary>
    /// Provides basic arithmetic operations: Add, Subtract, Multiply, and Divide.
    /// </summary>
    public class Calculator
    {
        /// <summary>
        /// Adds two integers and returns their sum.
        /// </summary>
        /// <param name="a">The first operand.</param>
        /// <param name="b">The second operand.</param>
        /// <returns>The sum of a and b.</returns>
        public int Add(int a, int b)
        {
            return a + b;
        }

        /// <summary>
        /// Subtracts the second integer from the first and returns the difference.
        /// </summary>
        /// <param name="a">The number to subtract from.</param>
        /// <param name="b">The number to subtract.</param>
        /// <returns>The difference of a minus b.</returns>
        public int Subtract(int a, int b)
        {
            return a - b;
        }

        /// <summary>
        /// Multiplies two integers and returns their product.
        /// </summary>
        /// <param name="a">The first factor.</param>
        /// <param name="b">The second factor.</param>
        /// <returns>The product of a and b.</returns>
        public int Multiply(int a, int b)
        {
            return a * b;
        }

        /// <summary>
        /// Divides the first integer by the second and returns the result as a double.
        /// Throws DivideByZeroException if the divisor is zero.
        /// </summary>
        /// <param name="a">The dividend (number to be divided).</param>
        /// <param name="b">The divisor (number to divide by). Must not be zero.</param>
        /// <returns>The quotient of a divided by b as a double.</returns>
        /// <exception cref="DivideByZeroException">Thrown when b is zero.</exception>
        public double Divide(int a, int b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Division by zero is not allowed.");
            }

            // Cast a to double before dividing to preserve decimal precision.
            // e.g. Divide(5, 2) returns 2.5, not 2.
            return (double)a / b;
        }

        // -------------------------------------------------------------------
        // Decimal overloads — used by the CalculatorEngine / MAUI app so that
        // the UI supports fractional numbers without floating-point surprises
        // (e.g. 0.1 + 0.2 == 0.3 exactly).
        // -------------------------------------------------------------------

        /// <summary>Adds two decimal numbers.</summary>
        public decimal Add(decimal a, decimal b) => a + b;

        /// <summary>Subtracts b from a.</summary>
        public decimal Subtract(decimal a, decimal b) => a - b;

        /// <summary>Multiplies two decimal numbers.</summary>
        public decimal Multiply(decimal a, decimal b) => a * b;

        /// <summary>
        /// Divides a by b. Throws DivideByZeroException if b is zero.
        /// </summary>
        public decimal Divide(decimal a, decimal b)
        {
            if (b == 0m)
            {
                throw new DivideByZeroException("Division by zero is not allowed.");
            }

            return a / b;
        }
    }
}
