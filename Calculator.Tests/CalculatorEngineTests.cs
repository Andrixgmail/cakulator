/*
 * CalculatorEngineTests.cs
 *
 * NUnit tests for CalculatorEngine — the logic behind the MAUI calculator's buttons.
 * Each test "presses" a sequence of keys and checks what the display shows.
 */

using NUnit.Framework;

namespace CalculatorApp.Tests
{
    [TestFixture]
    public class CalculatorEngineTests
    {
        private CalculatorEngine _engine = null!;

        [SetUp]
        public void SetUp() => _engine = new CalculatorEngine();

        /// <summary>Presses each space-separated key in order and returns the display.</summary>
        private string Press(string keys)
        {
            foreach (var key in keys.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                Assert.That(_engine.ProcessKey(key), Is.True, $"Key '{key}' was not recognised.");
            }
            return _engine.Display;
        }

        // ---------------- Entry ----------------

        [Test]
        public void StartsAtZero() => Assert.That(_engine.Display, Is.EqualTo("0"));

        [TestCase("1 2 3", "123")]
        [TestCase("0 0 7", "7")]
        [TestCase(". 5", "0.5")]
        [TestCase("1 . . 2", "1.2")]
        [TestCase("3 .", "3.")]
        public void TypingNumbers(string keys, string expected) =>
            Assert.That(Press(keys), Is.EqualTo(expected));

        [Test]
        public void InputIsLimitedTo16Digits()
        {
            Press("1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9");
            Assert.That(_engine.Display, Is.EqualTo("1234567890123456"));
        }

        [TestCase("1 2 3 ⌫", "12")]
        [TestCase("5 ⌫", "0")]
        [TestCase("1 . ⌫", "1")]
        [TestCase("5 ± ⌫", "0")]
        public void Backspace(string keys, string expected) =>
            Assert.That(Press(keys), Is.EqualTo(expected));

        [Test]
        public void BackspaceDoesNotEditAResult() =>
            Assert.That(Press("1 2 + 3 = ⌫"), Is.EqualTo("15"));

        // ---------------- Basic arithmetic ----------------

        [TestCase("2 + 3 =", "5")]
        [TestCase("9 - 1 2 =", "-3")]
        [TestCase("6 × 7 =", "42")]
        [TestCase("7 ÷ 2 =", "3.5")]
        [TestCase(". 1 + . 2 =", "0.3")]
        [TestCase("1 ÷ 3 =", "0.3333333333333333")]
        [TestCase("2 ÷ 3 =", "0.6666666666666667")]
        [TestCase("1 ÷ 3 × 3 =", "1")]
        public void Arithmetic(string keys, string expected) =>
            Assert.That(Press(keys), Is.EqualTo(expected));

        [Test]
        public void ChainedOperationsEvaluateLeftToRight()
        {
            Assert.That(Press("1 2 + 5 ×"), Is.EqualTo("17"));
            Assert.That(Press("2 ="), Is.EqualTo("34"));
        }

        [Test]
        public void ChangingTheOperatorReplacesIt() =>
            Assert.That(Press("5 + × 3 ="), Is.EqualTo("15"));

        [Test]
        public void RepeatedEqualsRepeatsLastOperation()
        {
            Assert.That(Press("5 + 3 ="), Is.EqualTo("8"));
            Assert.That(Press("="), Is.EqualTo("11"));
            Assert.That(Press("="), Is.EqualTo("14"));
        }

        [Test]
        public void EqualsWithoutSecondOperandUsesFirst() =>
            Assert.That(Press("5 + ="), Is.EqualTo("10"));

        [Test]
        public void ResultCanBeUsedInNextCalculation() =>
            Assert.That(Press("2 + 3 = × 4 ="), Is.EqualTo("20"));

        [Test]
        public void TypingAfterResultStartsNewNumber() =>
            Assert.That(Press("2 + 3 = 7"), Is.EqualTo("7"));

        [Test]
        public void ExpressionLineShowsHistory()
        {
            Press("1 2 +");
            Assert.That(_engine.Expression, Is.EqualTo("12 +"));
            Press("5 =");
            Assert.That(_engine.Expression, Is.EqualTo("12 + 5 ="));
        }

        // ---------------- Unary functions ----------------

        [TestCase("9 √", "3")]
        [TestCase("2 √", "1.414213562373095")]
        [TestCase("1 2 x²", "144")]
        [TestCase("4 1/x", "0.25")]
        [TestCase("5 ±", "-5")]
        [TestCase("5 ± ±", "5")]
        [TestCase("0 ±", "0")]
        [TestCase("5 0 %", "0.5")]
        public void UnaryFunctions(string keys, string expected) =>
            Assert.That(Press(keys), Is.EqualTo(expected));

        [Test]
        public void PercentOfFirstOperandWhenAdding() =>
            Assert.That(Press("2 0 0 + 1 0 % ="), Is.EqualTo("220"));

        [Test]
        public void PercentWhenMultiplying() =>
            Assert.That(Press("5 0 × 1 0 % ="), Is.EqualTo("5"));

        [Test]
        public void UnaryOnSecondOperand() =>
            Assert.That(Press("1 0 + 9 √ ="), Is.EqualTo("13"));

        [Test]
        public void ToggleSignOnResult() =>
            Assert.That(Press("2 + 3 = ±"), Is.EqualTo("-5"));

        // ---------------- Clearing ----------------

        [Test]
        public void ClearResetsEverything()
        {
            Press("1 2 + 5 C");
            Assert.That(_engine.Display, Is.EqualTo("0"));
            Assert.That(_engine.Expression, Is.Empty);
            Assert.That(Press("3 ="), Is.EqualTo("3"));
        }

        [Test]
        public void ClearEntryKeepsPendingOperation() =>
            Assert.That(Press("1 2 + 5 CE 3 ="), Is.EqualTo("15"));

        // ---------------- Errors ----------------

        [Test]
        public void DivideByZeroShowsError()
        {
            Assert.That(Press("5 ÷ 0 ="), Is.EqualTo("Cannot divide by zero"));
            Assert.That(_engine.HasError, Is.True);
        }

        [Test]
        public void ReciprocalOfZeroShowsError() =>
            Assert.That(Press("0 1/x"), Is.EqualTo("Cannot divide by zero"));

        [Test]
        public void SquareRootOfNegativeShowsError() =>
            Assert.That(Press("4 ± √"), Is.EqualTo("Invalid input"));

        [Test]
        public void OperatorsIgnoredWhileInError() =>
            Assert.That(Press("5 ÷ 0 = + ="), Is.EqualTo("Cannot divide by zero"));

        [Test]
        public void TypingADigitRecoversFromError()
        {
            Assert.That(Press("5 ÷ 0 = 7 + 1 ="), Is.EqualTo("8"));
            Assert.That(_engine.HasError, Is.False);
        }

        [Test]
        public void OverflowShowsError()
        {
            // 9999999999999999² repeatedly will exceed decimal's range (~7.9e28).
            Press("9 9 9 9 9 9 9 9 9 9 9 9 9 9 9 9 x² x²");
            Assert.That(_engine.Display, Is.EqualTo("Overflow"));
        }

        [Test]
        public void LargeResultsUseScientificNotation() =>
            Assert.That(Press("9 9 9 9 9 9 9 9 9 9 × 9 9 9 9 9 9 9 9 9 9 ="), Does.Contain("E+"));

        // ---------------- Memory ----------------

        [Test]
        public void MemoryAddRecallAndClear()
        {
            Press("5 M+ 3 M+");
            Assert.That(_engine.Memory, Is.EqualTo(8m));
            Assert.That(_engine.HasMemory, Is.True);

            Assert.That(Press("C MR"), Is.EqualTo("8"));
            Press("2 M−");
            Assert.That(_engine.Memory, Is.EqualTo(6m));

            Press("MC");
            Assert.That(_engine.HasMemory, Is.False);
        }

        [Test]
        public void MemoryRecallCanBeUsedAsOperand() =>
            Assert.That(Press("4 M+ C 1 0 + MR ="), Is.EqualTo("14"));

        // ---------------- Misc ----------------

        [Test]
        public void UnknownKeyIsRejected() => Assert.That(_engine.ProcessKey("?"), Is.False);

        [Test]
        public void ChangedEventFires()
        {
            int count = 0;
            _engine.Changed += (_, _) => count++;
            Press("1 + 1 =");
            Assert.That(count, Is.GreaterThanOrEqualTo(4));
        }

        // ---------------- Decimal overloads on Calculator ----------------

        [Test]
        public void CalculatorDecimalOverloads()
        {
            var calc = new Calculator();
            Assert.That(calc.Add(0.1m, 0.2m), Is.EqualTo(0.3m));
            Assert.That(calc.Subtract(1.5m, 0.25m), Is.EqualTo(1.25m));
            Assert.That(calc.Multiply(1.5m, 4m), Is.EqualTo(6m));
            Assert.That(calc.Divide(1m, 8m), Is.EqualTo(0.125m));
            Assert.Throws<DivideByZeroException>(() => calc.Divide(1m, 0m));
        }
    }
}
