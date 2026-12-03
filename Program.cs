using Avalonia;
using System;
using System.IO;

namespace FileNotifier;

class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        var lockDirectory = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "FileNotifier");

        Directory.CreateDirectory(lockDirectory);

        var lockPath = Path.Combine(lockDirectory, "instance.lock");

        using var lockFile = new FileStream(
            lockPath,
            FileMode.OpenOrCreate,
            FileAccess.ReadWrite,
            FileShare.ReadWrite);

        try
        {
            lockFile.Lock(0, 1);
        }
        catch (IOException)
        {
            Console.WriteLine(
                "Could not acquire the lock. " +
                "FileNotifier may already be running.");
            return;
        }

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}