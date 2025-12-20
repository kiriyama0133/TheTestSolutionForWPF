using System.Configuration;
using System.Data;
using System.Windows;
using ColorSwitchSolution.Services;

namespace ColorSwitchSolution;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private void OnStartup(object sender, StartupEventArgs e)
    {
        // App.xaml 中已经通过 MergedDictionaries 加载了默认主题
        // 标记为主题资源字典，以便 ThemeService 能够识别和替换
        var app = Application.Current;
        if (app?.Resources.MergedDictionaries.Count > 0)
        {
            var defaultTheme = app.Resources.MergedDictionaries[0];
            if (defaultTheme != null && defaultTheme.Source != null && 
                defaultTheme.Source.OriginalString.Contains("Theme.xaml"))
            {
                defaultTheme["ThemeResource"] = true;
            }
        }
    }
}
