using System.Linq;
using System.Windows;

namespace ColorSwitchSolution.Services;

/// <summary>
/// 主题切换服务：通过动态替换资源字典实现主题切换
/// </summary>
public static class ThemeService
{
    /// <summary>
    /// 切换主题
    /// </summary>
    /// <param name="themeName">主题名称（Light 或 Dark）</param>
    public static void SwitchTheme(string themeName)
    {
        var app = Application.Current;
        if (app?.Resources is not ResourceDictionary rootResources) return;
        
        // 移除现有的主题资源字典
        var themesToRemove = rootResources.MergedDictionaries
            .Where(d => d.Source?.OriginalString.Contains("Theme.xaml") == true)
            .ToList();
        
        foreach (var theme in themesToRemove)
        {
            rootResources.MergedDictionaries.Remove(theme);
        }
        
        // 加载新主题
        var assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
        var newTheme = new ResourceDictionary
        {
            Source = new System.Uri($"/{assemblyName};component/Themes/{themeName}Theme.xaml", System.UriKind.Relative)
        };
        
        rootResources.MergedDictionaries.Add(newTheme);
    }
    
    /// <summary>
    /// 获取当前主题名称
    /// </summary>
    public static string GetCurrentTheme()
    {
        var app = Application.Current;
        if (app?.Resources is not ResourceDictionary rootResources) return "Light";
        
        var currentTheme = rootResources.MergedDictionaries
            .FirstOrDefault(d => d.Source?.OriginalString.Contains("Theme.xaml") == true);
        
        if (currentTheme?.Source?.OriginalString.Contains("DarkTheme") == true)
            return "Dark";
        
        return "Light";
    }
}

