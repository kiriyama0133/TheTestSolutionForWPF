using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BehaviorsSolution;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _textBlockString;

    [ObservableProperty]
    private bool _isNavigationExpanded = true;

    [ObservableProperty]
    private ObservableCollection<NavigationItem> _navigationItems;

    [RelayCommand]
    private void LoadedExecute()
    {
        TextBlockString = "loaded!";
    }

    [RelayCommand]
    private void ToggleNavigation()
    {
        IsNavigationExpanded = !IsNavigationExpanded;
    }

    public MainViewModel()
    {
        TextBlockString = "Navigation Demo";
        NavigationItems = new ObservableCollection<NavigationItem>
        {
            new NavigationItem { Icon = "🏠", Title = "首页", Description = "Home" },
            new NavigationItem { Icon = "📊", Title = "仪表板", Description = "Dashboard" },
            new NavigationItem { Icon = "📁", Title = "文件", Description = "Files" },
            new NavigationItem { Icon = "⚙️", Title = "设置", Description = "Settings" },
            new NavigationItem { Icon = "👤", Title = "个人资料", Description = "Profile" },
            new NavigationItem { Icon = "📧", Title = "消息", Description = "Messages" },
            new NavigationItem { Icon = "🔔", Title = "通知", Description = "Notifications" },
            new NavigationItem { Icon = "❓", Title = "帮助", Description = "Help" }
        };
    }
}

public class NavigationItem
{
    public string Icon { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}