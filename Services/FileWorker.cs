using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Threading;
using FileNotifier.Models;

namespace FileNotifier.Services;

public class FileWorker
{
    private readonly DispatcherTimer _checkTimer;

    public FileWorker(uint timerSeconds)
    {
        _checkTimer = new()
        {
            Interval = TimeSpan.FromSeconds(timerSeconds)
        };

        _checkTimer.Tick += CheckTimer_Tick;
    }

    public void StartWorker()
    {
        MainWindow.Instance?.AddLog("Monitoring started");
        CheckItems();
        _checkTimer.Start();
    }
    
    public void StopWorker()
    {
        MainWindow.Instance?.AddLog("Monitoring stopped");
        _checkTimer.Stop();
    }

    private void CheckTimer_Tick(object? sender, EventArgs e)
        => CheckItems();

    private async void CheckItems()
    {
        for (int i = App.itemsList.Count - 1; i >= 0; i--)
        {
            var item = App.itemsList[i];
            bool exists = item.IsFolder ? Directory.Exists(item.Path) : File.Exists(item.Path);

            if (!exists)
            {
                string message = $"{item.DisplayName} was deleted or moved";

                MainWindow.Instance?.AddLog(message);
                await ShowNotify(message);

                App.itemsList.RemoveAt(i);
                continue;
            }

            try
            {
                DateTime modifiedUtc = item.IsFolder ? Directory.GetLastWriteTimeUtc(item.Path) : File.GetLastWriteTimeUtc(item.Path);

                var currentModified = new DateTimeOffset(modifiedUtc);

                if (item.LastModifiedAt is null)
                    item.LastModifiedAt = currentModified;
                else if (currentModified != item.LastModifiedAt.Value)
                {
                    string message = $"{item.DisplayName} was changed";

                    MainWindow.Instance?.AddLog(message);
                    await ShowNotify(message);

                    item.LastModifiedAt = currentModified;
                }
            }
            catch (IOException ex)
            {
                MainWindow.Instance?.AddLog(
                    $"Could not check {item.DisplayName}: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                MainWindow.Instance?.AddLog(
                    $"No access to {item.DisplayName}: {ex.Message}");
            }
        }
    }

    // Linux only for now
    private async Task ShowNotify(string message)
    {
        if (AppSettings.NotificationsDisabled)
            return;

        var startInfo = new ProcessStartInfo
        {
            FileName = "notify-send",
            UseShellExecute = false,
            RedirectStandardError = true
        };

        startInfo.ArgumentList.Add("FileNotifier");
        startInfo.ArgumentList.Add(message);

        using var process = Process.Start(startInfo);

        if (process is null)
        {
            MainWindow.Instance?.AddLog("Could not start notify-send");
            return;
        }

        string error = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
            MainWindow.Instance?.AddLog($"notify-send error: {error}");
    }
}