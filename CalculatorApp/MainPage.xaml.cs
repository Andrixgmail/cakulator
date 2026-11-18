using Microsoft.Maui.ApplicationModel.DataTransfer;

namespace CalculatorApp.UI;

/// <summary>
/// The calculator screen. All the maths and state live in <see cref="CalculatorEngine"/>
/// (in the Calculator class library); this page just forwards button presses
/// and redraws the display whenever the engine changes.
/// </summary>
public partial class MainPage : ContentPage
{
    private readonly CalculatorEngine _engine = new();

    public MainPage()
    {
        InitializeComponent();
        _engine.Changed += (_, _) => UpdateDisplay();
        UpdateDisplay();
    }

    /// <summary>Every key on the keypad uses this handler; the button's text is the key.</summary>
    private void OnKeyClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
        {
            _engine.ProcessKey(button.Text);
        }
    }

    /// <summary>Tapping the display copies the current value to the clipboard.</summary>
    private async void OnDisplayTapped(object? sender, TappedEventArgs e)
    {
        if (_engine.HasError) return;

        try
        {
            await Clipboard.Default.SetTextAsync(_engine.Display);
            ExpressionLabel.Text = "Copied to clipboard";
            await Task.Delay(1200);
            ExpressionLabel.Text = _engine.Expression;
        }
        catch
        {
            // Clipboard can be unavailable on some platforms; ignore.
        }
    }

    private void UpdateDisplay()
    {
        string text = _engine.Display;

        DisplayLabel.Text = text;
        ExpressionLabel.Text = _engine.Expression;

        // Shrink the font for long numbers / error messages so they fit.
        DisplayLabel.FontSize = text.Length switch
        {
            <= 8 => 56,
            <= 11 => 46,
            <= 14 => 38,
            <= 18 => 30,
            _ => 24
        };

        MemoryIndicator.IsVisible = _engine.HasMemory;
        MemoryClearButton.IsEnabled = _engine.HasMemory;
        MemoryRecallButton.IsEnabled = _engine.HasMemory;

        SemanticScreenReader.Announce(text);
    }

    // =======================================================================
    // Keyboard support (Windows desktop)
    // =======================================================================

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
#if WINDOWS
        if (Handler?.PlatformView is Microsoft.UI.Xaml.UIElement view)
        {
            view.PreviewKeyDown -= OnWindowsKeyDown;
            view.PreviewKeyDown += OnWindowsKeyDown;
        }
#endif
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
#if WINDOWS
        // Give the page keyboard focus so typing works immediately.
        EqualsButton.Focus();
#endif
    }

#if WINDOWS
    private void OnWindowsKeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
    {
        bool shift = Microsoft.UI.Input.InputKeyboardSource
            .GetKeyStateForCurrentThread(global::Windows.System.VirtualKey.Shift)
            .HasFlag(global::Windows.UI.Core.CoreVirtualKeyStates.Down);

        string? key = MapWindowsKey((int)e.Key, shift);
        if (key is not null && _engine.ProcessKey(key))
        {
            // Stop the focused button from also reacting (e.g. Enter "clicking" it).
            e.Handled = true;
        }
    }

    private static string? MapWindowsKey(int code, bool shift)
    {
        // Top-row digits (without Shift) and numpad digits
        if (!shift && code is >= 48 and <= 57) return ((char)code).ToString();
        if (code is >= 96 and <= 105) return (code - 96).ToString();

        return code switch
        {
            56 when shift => "*",          // Shift+8
            53 when shift => "%",          // Shift+5
            187 => shift ? "+" : "=",      // =/+ key
            189 => "-",                    // -/_ key
            190 or 110 => ".",             // . key, numpad .
            188 => ".",                    // , key
            191 or 111 => "/",             // / key, numpad /
            106 => "*",                    // numpad *
            107 => "+",                    // numpad +
            109 => "-",                    // numpad -
            13 => "=",                     // Enter
            8 => "Back",                   // Backspace
            27 => "C",                     // Esc
            46 => "CE",                    // Delete
            _ => null
        };
    }
#endif
}
