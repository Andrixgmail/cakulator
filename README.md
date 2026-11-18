# Calculator Application — .NET MAUI + NUnit Testing

A fully functional .NET MAUI calculator app (Windows, Android, iOS, macOS) backed by a C# calculator
library with a full NUnit test suite.

## Features

- Digits, decimal point, **+ − × ÷** with left-to-right chaining (`12 + 5 × 2 =` → 34)
- Repeated equals (`5 + 3 = = =` → 8, 11, 14) and operator replacement (`5 + × 3` → 15)
- **%** (`200 + 10 %` → 200 + 20), **√**, **x²**, **1/x**, **±**
- **C** (clear all), **CE** (clear entry), **⌫** (backspace)
- Memory: **MC, MR, M+, M−** (an "M" indicator shows when memory is in use)
- Error handling: divide by zero, √ of a negative, overflow
- Exact decimal arithmetic (`0.1 + 0.2` = `0.3`), results rounded to 16 significant digits, scientific notation for huge values
- History line showing the current expression (`12 + 5 =`)
- Tap the display to copy the result
- Keyboard input on Windows (digits, `+ - * / % .`, Enter, Backspace, Esc = C, Delete = CE)

---

## Project Structure

```
├── CalculatorApp.sln              ← Visual Studio solution file
├── Calculator/
│   ├── Calculator.csproj          ← Class library project
│   ├── Calculator.cs              ← Calculator class (Add, Subtract, Multiply, Divide)
│   └── CalculatorEngine.cs        ← Button/state logic used by the app (C, CE, %, √, memory...)
├── Calculator.Tests/
│   ├── Calculator.Tests.csproj    ← NUnit test project
│   ├── CalculatorTests.cs         ← Tests for the Calculator class
│   └── CalculatorEngineTests.cs   ← Tests for the calculator engine (key sequences)
└── CalculatorApp/
    ├── CalculatorApp.csproj       ← .NET MAUI app project
    ├── App.xaml                   ← Colours and button styles
    ├── MainPage.xaml              ← Calculator layout (display + keypad)
    ├── MainPage.xaml.cs           ← Wires buttons/keyboard to CalculatorEngine
    └── Platforms/                 ← Per-platform start-up code
```

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (the library and tests target .NET 8, the MAUI app targets .NET 10)
- The .NET MAUI workload: Visual Studio Installer → **.NET Multi-platform App UI development**, or `dotnet workload install maui`
- Visual Studio 2026 recommended

## Run the app

**Visual Studio:** open `CalculatorApp.sln`, right-click **CalculatorApp** → *Set as Startup Project*,
pick **Windows Machine** in the run dropdown and press **F5**.

**Command line (Windows):**

```bash
dotnet build CalculatorApp/CalculatorApp.csproj -f net10.0-windows10.0.19041.0
dotnet run --project CalculatorApp/CalculatorApp.csproj -f net10.0-windows10.0.19041.0
```

## Run the tests

### Option A — Command Line (Recommended)

```bash
# 1. Navigate into the repository folder
cd cakulator

# 2. Restore NuGet packages (NUnit, NUnit3TestAdapter, etc.)
dotnet restore

# 3. Build the library and tests
dotnet build Calculator.Tests/Calculator.Tests.csproj

# 4. Run all tests
dotnet test Calculator.Tests/Calculator.Tests.csproj --verbosity normal
```

### Option B — Visual Studio 2022

1. Open `CalculatorApp.sln` in Visual Studio.
2. Right-click the solution → **Restore NuGet Packages**.
3. Build the solution (**Ctrl+Shift+B**).
4. Open **Test Explorer** (Test → Test Explorer).
5. Click **Run All Tests**.

---

## NuGet Packages (auto-installed by `dotnet restore`)

| Package | Purpose |
|---|---|
| `NUnit` | Core testing framework (attributes, assertions) |
| `NUnit3TestAdapter` | Allows `dotnet test` and VS Test Explorer to discover NUnit tests |
| `Microsoft.NET.Test.Sdk` | Required test host for running tests via the .NET CLI |
| `NUnit.Analyzers` | Roslyn analyzers that warn about incorrect NUnit usage |

---

## Test Summary

| Method | Tests | Edge Cases Covered |
|---|---|---|
| `Add` | 5 (+ 4 TestCase) | Negatives, zero, large numbers |
| `Subtract` | 4 (+ 4 TestCase) | Negatives, zero, self-subtraction |
| `Multiply` | 5 (+ 4 TestCase) | Zero, identity (×1), negative×negative |
| `Divide` | 5 (+ 5 TestCase) | Decimals, zero dividend, negative÷zero |
| `CalculatorEngine` | ~70 (incl. TestCase) | Chaining, repeated =, %, √, x², 1/x, ±, C/CE/⌫, memory, ÷0, overflow |

---

## Expected Output (`dotnet test`)

```
Test run for Calculator.Tests.dll (.NETCoreApp,Version=v8.0)
Microsoft (R) Test Execution Command Line Tool Version 17.x

Starting test execution, please wait...

Passed!  - Failed: 0, Passed: ~110, Skipped: 0
```

---

## Answer to Assignment Question

**How does NUnit facilitate unit testing in C#?**

NUnit is a unit testing framework that lets you verify individual methods work correctly in isolation. Key features used in this project:

- **`[TestFixture]`** — marks `CalculatorTests` as a test class that NUnit should discover and run.
- **`[SetUp]`** — runs before *every* test, creating a fresh `Calculator` instance so tests never share or corrupt each other's state.
- **`[Test]`** — marks a method as a single, named test case. If the assertions inside pass, the test is green; if any fail, NUnit reports exactly which assertion failed and why.
- **`[TestCase(a, b, expected)]`** — runs the same test logic with different inputs without duplicating code. For example, `Divide_VariousInputs` runs 5 scenarios with one method.
- **`Assert.That(result, Is.EqualTo(expected))`** — the modern NUnit assertion style. It compares the actual result to the expected value and fails with a descriptive message if they differ.
- **`Assert.Throws<DivideByZeroException>(...)`** — verifies that a specific exception is thrown, which is how the division-by-zero edge case is tested.
