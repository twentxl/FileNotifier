using Avalonia.Controls;
using FileNotifier.Models;

namespace FileNotifier.Windows;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();

        BackgroundToggle.IsChecked = AppSettings.RunInBackground;
        DisableNotificationsToggle.IsChecked = AppSettings.NotificationsDisabled;

        BackgroundToggle.IsCheckedChanged += (_, _) =>
        {
            AppSettings.RunInBackground = BackgroundToggle.IsChecked == true;
        };

        DisableNotificationsToggle.IsCheckedChanged += (_, _) =>
        {
            AppSettings.NotificationsDisabled =
                DisableNotificationsToggle.IsChecked == true;
        };
    }
}