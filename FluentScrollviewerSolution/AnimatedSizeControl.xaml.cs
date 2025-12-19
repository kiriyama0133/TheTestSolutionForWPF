using System.Windows;
using System.Windows.Controls;

namespace FluentScrollviewerSolution;

/// <summary>
/// AnimatedSizeControl.xaml 的交互逻辑
/// 使用 PropertyChangedTrigger 实现自动的二阶缓动动画
/// </summary>
public partial class AnimatedSizeControl : UserControl
{
    // 目标宽度依赖属性
    public static readonly DependencyProperty TargetWidthProperty =
        DependencyProperty.Register(
            nameof(TargetWidth),
            typeof(double),
            typeof(AnimatedSizeControl),
            new PropertyMetadata(300.0, OnTargetSizeChanged));
    
    // 目标高度依赖属性
    public static readonly DependencyProperty TargetHeightProperty =
        DependencyProperty.Register(
            nameof(TargetHeight),
            typeof(double),
            typeof(AnimatedSizeControl),
            new PropertyMetadata(200.0, OnTargetSizeChanged));
    
    public double TargetWidth
    {
        get => (double)GetValue(TargetWidthProperty);
        set => SetValue(TargetWidthProperty, value);
    }
    
    public double TargetHeight
    {
        get => (double)GetValue(TargetHeightProperty);
        set => SetValue(TargetHeightProperty, value);
    }
    
    public AnimatedSizeControl()
    {
        InitializeComponent();
        
        // 初始化动画目标元素的尺寸
        if (AnimatedBorder != null)
        {
            AnimatedBorder.Width = TargetWidth;
            AnimatedBorder.Height = TargetHeight;
        }
    }
    
    /// <summary>
    /// 当目标尺寸改变时的回调（用于初始化，实际动画由 PropertyChangedTrigger 触发）
    /// </summary>
    private static void OnTargetSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        // PropertyChangedTrigger 会自动处理动画
        // 这里可以添加额外的逻辑（如果需要）
    }
    
    protected override void OnInitialized(System.EventArgs e)
    {
        base.OnInitialized(e);
        
        // 确保初始尺寸设置正确
        if (AnimatedBorder != null)
        {
            AnimatedBorder.Width = TargetWidth;
            AnimatedBorder.Height = TargetHeight;
        }
    }
}

