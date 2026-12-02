using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Themes.Fluent;
using Avalonia.Styling;
using ExamlyPro.Data;
using ExamlyPro.Services;
using ExamlyPro.Views;

namespace ExamlyPro;
public sealed class App : Application
{
    public override void Initialize()
    {
        RequestedThemeVariant = ThemeVariant.Dark;
        Styles.Add(new FluentTheme());
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var store = new JsonStore();
            var users = new UserService(store);
            var exams = new ExamService(store);
            desktop.MainWindow = new MainWindow(users, exams);
        }
        base.OnFrameworkInitializationCompleted();
    }
}