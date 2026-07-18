using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Extensions.DependencyInjection;
using Shift.Core.Models;
using Shift.Core.ViewModels;

namespace Shift.App.Views;

public sealed partial class SettingsPage : Page
{
    public SettingsViewModel ViewModel { get; }

    public SettingsPage()
    {
        ViewModel = ((App)Application.Current).Host.Services.GetRequiredService<SettingsViewModel>();
        this.InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        await ViewModel.LoadDataAsync();
    }

    private async void BackupButton_Click(object sender, RoutedEventArgs e)
    {
        var picker = new Windows.Storage.Pickers.FileSavePicker();
        var window = ((App)Application.Current).GetType().GetProperty("MainWindow")?.GetValue(Application.Current);
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);
        
        picker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.DocumentsLibrary;
        picker.FileTypeChoices.Add("Shift Backup Zip", new System.Collections.Generic.List<string>() { ".zip" });
        picker.SuggestedFileName = $"Shift_Backup_{DateTime.Now:yyyyMMdd_HHmmss}";
        
        var file = await picker.PickSaveFileAsync();
        if (file != null)
        {
            var services = ((App)Application.Current).Host.Services;
            var backupService = services.GetRequiredService<Shift.Core.Services.IBackupService>();
            
            try
            {
                await backupService.BackupAsync(file.Path);
                
                var dialog = new ContentDialog
                {
                    Title = "Success",
                    Content = "Backup created successfully.",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };
                await dialog.ShowAsync();
            }
            catch (Exception ex)
            {
                var dialog = new ContentDialog
                {
                    Title = "Error",
                    Content = $"Failed to create backup: {ex.Message}",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };
                await dialog.ShowAsync();
            }
        }
    }

    private async void RestoreButton_Click(object sender, RoutedEventArgs e)
    {
        var picker = new Windows.Storage.Pickers.FileOpenPicker();
        var window = ((App)Application.Current).GetType().GetProperty("MainWindow")?.GetValue(Application.Current);
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);
        
        picker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.DocumentsLibrary;
        picker.FileTypeFilter.Add(".zip");
        
        var file = await picker.PickSingleFileAsync();
        if (file != null)
        {
            var services = ((App)Application.Current).Host.Services;
            var backupService = services.GetRequiredService<Shift.Core.Services.IBackupService>();
            
            try
            {
                await backupService.RestoreAsync(file.Path);
                
                var dialog = new ContentDialog
                {
                    Title = "Restore Successful",
                    Content = "Database restored successfully. The application will now close. Please relaunch it manually.",
                    CloseButtonText = "Close App",
                    XamlRoot = this.XamlRoot
                };
                await dialog.ShowAsync();
                
                Application.Current.Exit();
            }
            catch (Exception ex)
            {
                var dialog = new ContentDialog
                {
                    Title = "Error",
                    Content = $"Failed to restore backup: {ex.Message}",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };
                await dialog.ShowAsync();
            }
        }
    }

    private async void Counter_GotFocus(object sender, RoutedEventArgs e)
    {
        if (sender is TextBox textBox && textBox.IsReadOnly)
        {
            var dialog = new ContentDialog
            {
                Title = "Edit Counter?",
                Content = "Editing the current counter directly can lead to duplicate document numbers. Are you absolutely sure you want to do this?",
                PrimaryButtonText = "Yes, unlock",
                CloseButtonText = "Cancel",
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                textBox.IsReadOnly = false;
            }
            else
            {
                this.Focus(FocusState.Programmatic);
            }
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is NumberSeriesModel model)
        {
            ViewModel.SaveSeriesCommand.Execute(model);
        }
    }
}
