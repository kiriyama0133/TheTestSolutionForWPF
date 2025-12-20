using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ColorSwitchSolution.Services;

namespace ColorSwitchSolution;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _currentTheme = "Light";
    
    [ObservableProperty]
    private string _themeButtonText = "切换到深色主题";
    
    [RelayCommand]
    private void ToggleTheme()
    {
        if (CurrentTheme == "Light")
        {
            ThemeService.SwitchTheme("Dark");
            CurrentTheme = "Dark";
            ThemeButtonText = "切换到浅色主题";
        }
        else
        {
            ThemeService.SwitchTheme("Light");
            CurrentTheme = "Light";
            ThemeButtonText = "切换到深色主题";
        }
    }
    
    public MainViewModel()
    {
        // 初始化主题
        CurrentTheme = ThemeService.GetCurrentTheme();
        ThemeButtonText = CurrentTheme == "Light" ? "切换到深色主题" : "切换到浅色主题";
    }
}

