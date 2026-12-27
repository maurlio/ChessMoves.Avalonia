using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ChessMoves.App.ViewModels;
using ChessMoves.App.Views;

namespace ChessMoves.App;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(new ChessMoves.Domain.Movement.MoveCalculator()),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}