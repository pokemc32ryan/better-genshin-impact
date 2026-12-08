using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using BetterGenshinImpact.Mac.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BetterGenshinImpact;

/// <summary>
/// Avalonia Application entry for macOS. Also exposes BetterGI's static service locator
/// (<see cref="GetService{T}"/> and <see cref="GetLogger{T}"/>) expected by BetterGI core modules.
/// </summary>
public partial class App : Application
{
    public static IServiceProvider ServiceProvider { get; internal set; } = null!;

    public static T? GetService<T>() where T : class
        => ServiceProvider?.GetService<T>();

    public static object? GetService(Type type)
        => ServiceProvider?.GetService(type);

    public static ILogger<T> GetLogger<T>()
        => ServiceProvider?.GetService<ILogger<T>>()
           ?? LoggerFactory.Create(_ => { }).CreateLogger<T>();

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
