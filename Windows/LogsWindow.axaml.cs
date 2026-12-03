using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FileNotifier.Windows;

public partial class LogsWindow : Window
{
    public event EventHandler? ClearLogsRequested;
    
    public LogsWindow()
    {
        InitializeComponent();
    }

    public void SetLogs(string text)
        => LogsTextBox.Text = text;
    
    private void ClearLogs_Click(object? sender, RoutedEventArgs e)
        => ClearLogsRequested?.Invoke(this, EventArgs.Empty);
}