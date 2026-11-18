namespace CalculatorApp.UI;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Width/Height only apply on desktop (Windows / Mac); phones ignore them.
        return new Window(new MainPage())
        {
            Title = "Calculator",
            Width = 380,
            Height = 640,
            MinimumWidth = 320,
            MinimumHeight = 520
        };
    }
}
