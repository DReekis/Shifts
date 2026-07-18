using Microsoft.UI.Xaml.Controls;
using Microsoft.Extensions.DependencyInjection;
using Shift.Core.ViewModels;

namespace Shift.App.Views;

public sealed partial class SetupPage : Page
{
    public SetupViewModel ViewModel { get; }

    public SetupPage()
    {
        ViewModel = ((App)Microsoft.UI.Xaml.Application.Current).Host.Services.GetRequiredService<SetupViewModel>();
        this.InitializeComponent();
    }
}
