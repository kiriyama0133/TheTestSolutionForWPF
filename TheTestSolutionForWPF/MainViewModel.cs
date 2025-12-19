using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace TheTestSolutionForWPF;

partial class MainViewModel : ObservableObject
{
    [ObservableProperty] public partial bool IsLoading { get; private set; }
    
    [RelayCommand]
    private async Task LoadAsync()
    {
        IsLoading = true;
        await Task.Delay(3000);
        IsLoading = false;
    }
}