/*
 * CalculatorEngine.cs
 *
 * The state machine behind the calculator UI. It turns button presses
 * ("7", "+", "=", "C", ...) into a display string, the same way a
 * standard desktop calculator behaves:
 *
 *   - chained operations          12 + 5 × 2 =   → 34  (evaluated left to right)
 *   - repeated equals             5 + 3 = = =    → 8, 11, 14
 *   - operator replacement        5 + × 3 =      → 15
 *   - percent                     200 + 10 %     → 200 + 20
 *   - unary functions             √, x², 1/x, ±
 *   - editing                     C, CE, ⌫
 *   - memory                      MC, MR, M+, M−
 *   - error handling              ÷ 0, √ of a negative, overflow
 *
 * The engine has no UI dependencies so it can be unit-tested with NUnit
 * and reused by any front end (MAUI, console, WPF...).
 */

using System.Globalization;

namespace CalculatorApp
{
    /// <summary>A binary arithmetic operation.</summary>
    public enum Operation
    {
        Add,
        Subtract,
        Multiply,
        Divide
    }

    /// <summary>
    /// Holds the state of an interactive calculator and exposes the text to show.
    /// </summary>
    public class CalculatorEngine
    {
        /// <summary>Maximum number of digits the user may type into one number.</summary>
        public const int MaxInputDigits = 16;

        /// <summary>Significant digits shown for calculated results.</summary>
        private const int DisplayPrecision = 16;

        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private readonly Calculator _calculator = new();

        // The number currently being typed or shown, as text (keeps "0." and "-0" while typing).
        private string _entry = "0";

        // Left-hand operand waiting for the second operand.
        private decimal _accumulator;

        // Operation chosen but not yet applied.
        private Operation? _pendingOperation;

        // True when the next digit should start a new number instead of appending.
        private bool _startNewEntry = true;

        // True once the user has supplied a right-hand operand after choosing an operation.
        private bool _operandEntered;

        // Remembered for "repeated equals" (5 + 3 = = → 11).
        private Operation? _lastOperation;
        private decimal _lastOperand;

        private decimal _memory;

        /// <summary>Raised whenever <see cref="Display"/>, <see cref="Expression"/> or memory change.</summary>
        public event EventHandler? Changed;

        /// <summary>The main display text (the current number, a result, or an error message).</summary>
        public string Display { get; private set; } = "0";

        /// <summary>The smaller history line above the display, e.g. "12 + 5 =".</summary>
        public string Expression { get; private set; } = string.Empty;

        /// <summary>True when the calculator is showing an error and needs C/CE or a new number.</summary>
        public bool HasError { get; private set; }

        /// <summary>True when a non-zero value is stored in memory.</summary>
        public bool HasMemory => _memory != 0m;

        /// <summary>The value currently stored in memory.</summary>
        public decimal Memory => _memory;

        /// <summary>The numeric value of what is on the display (0 when in an error state).</summary>
        public decimal CurrentValue => HasError ? 0m : ParseEntry();

        // ===================================================================
        // Key dispatcher — lets a UI wire every button to a single handler.
        // ===================================================================

        /// <summary>
        /// Processes a key/button label. Accepts digits, ".", "+", "-", "−", "*", "×", "x",
        /// "/", "÷", "=", "C", "CE", "⌫"/"Back", "±", "%", "√", "x²", "1/x", "MC", "MR", "M+", "M-"/"M−".
        /// </summary>
        /// <returns>True if the key was recognised.</returns>
        public bool ProcessKey(string key)
        {
            if (string.IsNullOrEmpty(key)) return false;

            if (key.Length == 1 && char.IsDigit(key[0]))
            {
                InputDigit(key[0] - '0');
                return true;
            }

            switch (key)
            {
                case ".": case ",": InputDecimalPoint(); return true;
                case "+": SetOperation(Operation.Add); return true;
                case "-": case "−": case "–": SetOperation(Operation.Subtract); return true;
                case "*": case "×": case "x": case "X": SetOperation(Operation.Multiply); return true;
                case "/": case "÷": SetOperation(Operation.Divide); return true;
                case "=": case "Enter": Evaluate(); return true;
                case "C": case "Esc": case "Escape": Clear(); return true;
                case "CE": case "Delete": ClearEntry(); return true;
                case "⌫": case "Back": case "Backspace": Backspace(); return true;
                case "±": case "+/-": ToggleSign(); return true;
                case "%": Percent(); return true;
                case "√": SquareRoot(); return true;
                case "x²": Square(); return true;
                case "1/x": Reciprocal(); return true;
                case "MC": MemoryClear(); return true;
                case "MR": MemoryRecall(); return true;
                case "M+": MemoryAdd(); return true;
                case "M-": case "M−": MemorySubtract(); return true;
                default: return false;
            }
        }

        // ===================================================================
        // Number entry
        // ===================================================================

        /// <summary>Types a digit 0-9.</summary>
        public void InputDigit(int digit)
        {
            if (digit < 0 || digit > 9) throw new ArgumentOutOfRangeException(nameof(digit));

            if (HasError) Clear();

            if (_startNewEntry)
            {
                _entry = digit.ToString(Inv);
                _startNewEntry = false;
            }
            else if (_entry == "0")
            {
                _entry = digit.ToString(Inv);
            }
            else if (_entry == "-0")
            {
                _entry = "-" + digit.ToString(Inv);
            }
            else
            {
                if (CountDigits(_entry) >= MaxInputDigits) return;
                _entry += digit.ToString(Inv);
            }

            _operandEntered = true;
            ShowEntry();
        }

        /// <summary>Types the decimal point.</summary>
        public void InputDecimalPoint()
        {
            if (HasError) Clear();

            if (_startNewEntry)
            {
                _entry = "0.";
                _startNewEntry = false;
            }
            else if (!_entry.Contains('.'))
            {
                _entry += ".";
            }

            _operandEntered = true;
            ShowEntry();
        }

        /// <summary>Removes the last typed character. Does nothing to a calculated result.</summary>
        public void Backspace()
        {
            if (HasError)
            {
                Clear();
                return;
            }

            if (_startNewEntry)
            {
                // Like Windows Calculator: after "=", backspace just clears the history line.
                if (_pendingOperation is null && Expression.Length > 0)
                {
                    Expression = string.Empty;
                    OnChanged();
                }
                return;
            }

            _entry = _entry.Length > 1 ? _entry[..^1] : "0";
            if (_entry == "-" || _entry == "-0" || _entry.Length == 0) _entry = "0";
            ShowEntry();
        }

        // ===================================================================
        // Clearing
        // ===================================================================

        /// <summary>C — resets everything except memory.</summary>
        public void Clear()
        {
            _entry = "0";
            _accumulator = 0m;
            _pendingOperation = null;
            _lastOperation = null;
            _lastOperand = 0m;
            _startNewEntry = true;
            _operandEntered = false;
            HasError = false;
            Expression = string.Empty;
            ShowEntry();
        }

        /// <summary>CE — clears the current number but keeps the pending operation.</summary>
        public void ClearEntry()
        {
            if (HasError)
            {
                Clear();
                return;
            }

            if (_pendingOperation is null && _startNewEntry)
            {
                // After "=", CE behaves like C for the history line.
                Expression = string.Empty;
                _lastOperation = null;
            }

            _entry = "0";
            _startNewEntry = true;
            if (_pendingOperation is not null) _operandEntered = true; // operand is now 0
            ShowEntry();
        }

        // ===================================================================
        // Binary operations
        // ===================================================================

        /// <summary>Chooses +, −, × or ÷. Applies any pending operation first (left-to-right chaining).</summary>
        public void SetOperation(Operation operation)
        {
            if (HasError) return;

            if (_pendingOperation is not null && _operandEntered)
            {
                // e.g. "12 + 5 ×" → compute 17 first.
                if (!TryApply(_accumulator, _pendingOperation.Value, ParseEntry(), out var result))
                    return;
                _accumulator = result;
                SetEntryFromValue(result);
            }
            else if (_pendingOperation is null)
            {
                _accumulator = ParseEntry();
            }
            // else: operator pressed twice in a row → just replace it.

            _pendingOperation = operation;
            _lastOperation = null;
            _startNewEntry = true;
            _operandEntered = false;
            Expression = $"{Format(_accumulator)} {Symbol(operation)}";
            ShowEntry();
        }

        /// <summary>= — evaluates the pending operation, or repeats the last one.</summary>
        public void Evaluate()
        {
            if (HasError) return;

            decimal left, right;
            Operation op;

            if (_pendingOperation is not null)
            {
                op = _pendingOperation.Value;
                left = _accumulator;
                // "5 + =" uses 5 as the second operand (5 + 5), like Windows Calculator.
                right = _operandEntered ? ParseEntry() : _accumulator;
            }
            else if (_lastOperation is not null)
            {
                op = _lastOperation.Value;
                left = ParseEntry();
                right = _lastOperand;
            }
            else
            {
                Expression = $"{Format(ParseEntry())} =";
                _startNewEntry = true;
                ShowEntry();
                return;
            }

            string expression = $"{Format(left)} {Symbol(op)} {Format(right)} =";
            if (!TryApply(left, op, right, out var result))
            {
                Expression = expression;
                OnChanged();
                return;
            }

            _lastOperation = op;
            _lastOperand = right;
            _pendingOperation = null;
            _accumulator = result;
            _operandEntered = false;
            _startNewEntry = true;
            Expression = expression;
            SetEntryFromValue(result);
            ShowEntry();
        }

        // ===================================================================
        // Unary operations
        // ===================================================================

        /// <summary>± — negates the current number.</summary>
        public void ToggleSign()
        {
            if (HasError) return;

            if (!_startNewEntry)
            {
                // While typing, flip the text so "0." or "12." keep their trailing point.
                _entry = _entry.StartsWith('-') ? _entry[1..] : "-" + _entry;
                if (_entry == "-0") _entry = "0";
            }
            else
            {
                decimal value = ParseEntry();
                if (value == 0m) return;
                SetEntryFromValue(-value);
            }

            _operandEntered = true;
            ShowEntry();
        }

        /// <summary>
        /// % — with + or − pending, turns the entry into a percentage of the first operand
        /// (200 + 10% → 200 + 20). Otherwise divides the entry by 100.
        /// </summary>
        public void Percent()
        {
            if (HasError) return;

            decimal value = ParseEntry();
            decimal result = _pendingOperation is Operation.Add or Operation.Subtract
                ? _accumulator * value / 100m
                : value / 100m;

            ApplyUnaryResult(result);
        }

        /// <summary>√ — square root of the current number.</summary>
        public void SquareRoot()
        {
            if (HasError) return;

            decimal value = ParseEntry();
            if (value < 0m)
            {
                SetError("Invalid input");
                return;
            }

            ApplyUnaryResult(DecimalSqrt(value));
        }

        /// <summary>x² — squares the current number.</summary>
        public void Square()
        {
            if (HasError) return;

            decimal value = ParseEntry();
            try
            {
                ApplyUnaryResult(_calculator.Multiply(value, value));
            }
            catch (OverflowException)
            {
                SetError("Overflow");
            }
        }

        /// <summary>1/x — reciprocal of the current number.</summary>
        public void Reciprocal()
        {
            if (HasError) return;

            decimal value = ParseEntry();
            try
            {
                ApplyUnaryResult(_calculator.Divide(1m, value));
            }
            catch (DivideByZeroException)
            {
                SetError("Cannot divide by zero");
            }
            catch (OverflowException)
            {
                SetError("Overflow");
            }
        }

        // ===================================================================
        // Memory
        // ===================================================================

        /// <summary>MC — clears memory.</summary>
        public void MemoryClear()
        {
            _memory = 0m;
            OnChanged();
        }

        /// <summary>MR — recalls the memory value into the display.</summary>
        public void MemoryRecall()
        {
            if (HasError) Clear();
            ApplyUnaryResult(_memory);
        }

        /// <summary>M+ — adds the displayed number to memory.</summary>
        public void MemoryAdd()
        {
            if (HasError) return;
            try
            {
                _memory = _calculator.Add(_memory, ParseEntry());
            }
            catch (OverflowException)
            {
                SetError("Overflow");
                return;
            }
            _startNewEntry = true;
            OnChanged();
        }

        /// <summary>M− — subtracts the displayed number from memory.</summary>
        public void MemorySubtract()
        {
            if (HasError) return;
            try
            {
                _memory = _calculator.Subtract(_memory, ParseEntry());
            }
            catch (OverflowException)
            {
                SetError("Overflow");
                return;
            }
            _startNewEntry = true;
            OnChanged();
        }

        // ===================================================================
        // Formatting helpers (public so the UI / tests can reuse them)
        // ===================================================================

        /// <summary>The display symbol for an operation.</summary>
        public static string Symbol(Operation operation) => operation switch
        {
            Operation.Add => "+",
            Operation.Subtract => "−",
            Operation.Multiply => "×",
            Operation.Divide => "÷",
            _ => "?"
        };

        /// <summary>
        /// Formats a result for display: rounds to 16 significant digits, trims trailing
        /// zeros and switches to scientific notation for very large or very small values.
        /// </summary>
        public static string Format(decimal value)
        {
            if (value == 0m) return "0";

            decimal abs = Math.Abs(value);
            if (abs >= 1e16m || abs < 1e-15m)
            {
                return ((double)value).ToString("0.###############E+0", Inv);
            }

            int integerDigits = abs >= 1m ? (int)Math.Floor(Math.Log10((double)abs)) + 1 : 0;
            int decimals = Math.Clamp(DisplayPrecision - integerDigits, 0, 28);
            decimal rounded = Math.Round(value, decimals, MidpointRounding.AwayFromZero);

            string text = rounded.ToString("0.############################", Inv);
            return text == "-0" ? "0" : text;
        }

        // ===================================================================
        // Internals
        // ===================================================================

        private bool TryApply(decimal left, Operation op, decimal right, out decimal result)
        {
            try
            {
                result = op switch
                {
                    Operation.Add => _calculator.Add(left, right),
                    Operation.Subtract => _calculator.Subtract(left, right),
                    Operation.Multiply => _calculator.Multiply(left, right),
                    Operation.Divide => _calculator.Divide(left, right),
                    _ => throw new InvalidOperationException()
                };
                return true;
            }
            catch (DivideByZeroException)
            {
                SetError("Cannot divide by zero");
            }
            catch (OverflowException)
            {
                SetError("Overflow");
            }

            result = 0m;
            return false;
        }

        private void ApplyUnaryResult(decimal result)
        {
            SetEntryFromValue(result);
            _startNewEntry = true;
            _operandEntered = true;
            ShowEntry();
        }

        private void SetEntryFromValue(decimal value)
        {
            // Store the full-precision value as text so follow-on maths keeps precision,
            // while the display shows the rounded form.
            _entry = value.ToString(Inv);
        }

        private decimal ParseEntry()
        {
            string text = _entry.EndsWith('.') ? _entry[..^1] : _entry;
            return decimal.TryParse(text, NumberStyles.Float, Inv, out var value) ? value : 0m;
        }

        private void ShowEntry()
        {
            Display = _startNewEntry ? Format(ParseEntry()) : _entry;
            OnChanged();
        }

        private void SetError(string message)
        {
            HasError = true;
            Display = message;
            _pendingOperation = null;
            _lastOperation = null;
            _operandEntered = false;
            _startNewEntry = true;
            _entry = "0";
            OnChanged();
        }

        private void OnChanged() => Changed?.Invoke(this, EventArgs.Empty);

        private static int CountDigits(string text)
        {
            int count = 0;
            foreach (char c in text)
                if (char.IsDigit(c)) count++;
            return count;
        }

        /// <summary>Newton's method square root at full decimal precision.</summary>
        private static decimal DecimalSqrt(decimal value)
        {
            if (value == 0m) return 0m;

            decimal guess = (decimal)Math.Sqrt((double)value);
            for (int i = 0; i < 10; i++)
            {
                if (guess == 0m) break;
                decimal next = (guess + value / guess) / 2m;
                if (next == guess) break;
                guess = next;
            }
            return guess;
        }
    }
}
