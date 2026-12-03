using System;
using System.Text;
using System.Diagnostics;
using System.IO;
using FileNotifier.Services;
using FileNotifier.Models;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Input;
using FileNotifier.Windows;

namespace FileNotifier;

public partial class MainWindow : Window
{
    public static MainWindow? Instance;
    private SettingsWindow? _settingsWindow;
    private readonly StringBuilder _logs = new();
    private LogsWindow? _logsWindow;
    private readonly FileWorker worker = new FileWorker(1);

    public MainWindow()
    {
        InitializeComponent();
        Instance = this;

        ItemsList.ItemsSource = App.itemsList;
        App.itemsList.CollectionChanged += (_, _) => UpdateEmptyState();

        UpdateEmptyState();
    }

    private void Minimize_Click(object? sender, RoutedEventArgs e)
        => WindowState = WindowState.Minimized;

    private void Maximize_Click(object? sender, RoutedEventArgs e)
        => ToggleMaximize();

    private void Close_Click(object? sender, RoutedEventArgs e)
    {
        if (AppSettings.RunInBackground) 
            Hide();
        else 
            Close();
    }

    private void ToggleMaximize()
        => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void TitleBar_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        if (e.ClickCount == 2)
        {
            ToggleMaximize();
            e.Handled = true;
            return;
        }

        BeginMoveDrag(e);
    }

    private async void AddFiles_Click(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Select files",
                AllowMultiple = true
            });

        foreach (var file in files)
        {
            var path = file.TryGetLocalPath();

            if (path is not null)
                AddItem(path, isFolder: false);
        }
    }

    private async void AddFolder_Click(object? sender, RoutedEventArgs e)
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(
            new FolderPickerOpenOptions
            {
                Title = "Select folders",
                AllowMultiple = true
            });

        foreach (var folder in folders)
        {
            var path = folder.TryGetLocalPath();

            if (path is not null)
                AddItem(path, isFolder: true);
        }
    }

    private void AddItem(string path, bool isFolder)
    {
        foreach (var item in App.itemsList)
        {
            if (string.Equals(item.Path, path, StringComparison.Ordinal))
                return;
        }

        App.itemsList.Add(new WatchItem(path, isFolder));
        AddLog($"File added: {path}");
    }

    private void RemoveItem_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: WatchItem item })
        {
            App.itemsList.Remove(item);
            AddLog($"File removed: {item.Path}");
        }
    }

    private void NotificationsToggle_Changed(object? sender, RoutedEventArgs e)
    {
        if (NotificationsToggle.IsChecked == true)
            worker.StartWorker();
        else
            worker.StopWorker();
    }

    private void RemoveAll_Click(object? sender, RoutedEventArgs e)
    {
        if (App.itemsList.Count == 0)
            return;

        App.itemsList.Clear();
        AddLog("Watched items cleared");
    }

    private void SettingsButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_settingsWindow is not null)
        {
            _settingsWindow.Activate();
            return;
        }

        var window = new SettingsWindow();
        _settingsWindow = window;

        window.Closed += (_, _) => _settingsWindow = null;
        window.Show(this);
    }

    private void LogsButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_logsWindow is not null)
        {
            _logsWindow.Activate();
            return;
        }

        var window = new LogsWindow();
        _logsWindow = window;

        window.ClearLogsRequested += (_, _) =>
        {
            _logs.Clear();
            window.SetLogs(string.Empty);
        };

        window.SetLogs(_logs.ToString());

        window.Closed += (_, _) =>
        {
            _logsWindow = null;
        };

        window.Show(this);
    }

    private void OpenLocation_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not MenuItem { Tag: WatchItem item })
            return;

        string? folderPath = item.IsFolder
            ? item.Path
            : Path.GetDirectoryName(item.Path);

        if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath))
        {
            AddLog($"Folder not found: {folderPath ?? item.Path}");
            return;
        }

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "xdg-open",
                UseShellExecute = false
            };

            startInfo.ArgumentList.Add(folderPath);

            Process.Start(startInfo)?.Dispose();
        }
        catch (Exception ex)
        {
            AddLog($"Could not open folder: {ex.Message}");
        }
    }

    public void AddLog(string message)
    {
        string line = $"[{DateTime.Now:HH:mm:ss}] {message}";

        _logs.AppendLine(line);

        _logsWindow?.SetLogs(_logs.ToString());
    }

    private void UpdateEmptyState()
    {
        EmptyState.IsVisible = App.itemsList.Count == 0;
        ItemsCountText.Text = $"Added: {App.itemsList.Count}";
    }
}