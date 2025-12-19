using System;
using System.Windows;
using System.Windows.Media.Animation;
using Microsoft.Xaml.Behaviors;

namespace FluentScrollviewerSolution;

/// <summary>
/// 自定义 Action：当目标宽度/高度改变时，自动计算与当前值的差值，并执行二阶缓动动画
/// </summary>
public class AnimateToTargetSizeAction : TriggerAction<FrameworkElement>
{
    // 目标对象（要动画化的元素）
    public FrameworkElement TargetObject
    {
        get => (FrameworkElement)GetValue(TargetObjectProperty);
        set => SetValue(TargetObjectProperty, value);
    }
    
    public static readonly DependencyProperty TargetObjectProperty =
        DependencyProperty.Register(nameof(TargetObject), typeof(FrameworkElement), 
            typeof(AnimateToTargetSizeAction), new PropertyMetadata(null));
    
    // 目标宽度
    public double TargetWidth
    {
        get => (double)GetValue(TargetWidthProperty);
        set => SetValue(TargetWidthProperty, value);
    }
    
    public static readonly DependencyProperty TargetWidthProperty =
        DependencyProperty.Register(nameof(TargetWidth), typeof(double), 
            typeof(AnimateToTargetSizeAction), new PropertyMetadata(double.NaN));
    
    // 目标高度
    public double TargetHeight
    {
        get => (double)GetValue(TargetHeightProperty);
        set => SetValue(TargetHeightProperty, value);
    }
    
    public static readonly DependencyProperty TargetHeightProperty =
        DependencyProperty.Register(nameof(TargetHeight), typeof(double), 
            typeof(AnimateToTargetSizeAction), new PropertyMetadata(double.NaN));
    
    // 动画持续时间
    public Duration Duration { get; set; } = new Duration(TimeSpan.FromSeconds(0.2));
    
    // 缓动函数（默认使用二阶缓动 CubicEase）
    public IEasingFunction EasingFunction
    {
        get => (IEasingFunction)GetValue(EasingFunctionProperty);
        set => SetValue(EasingFunctionProperty, value);
    }
    
    public static readonly DependencyProperty EasingFunctionProperty =
        DependencyProperty.Register(
            nameof(EasingFunction), 
            typeof(IEasingFunction), 
            typeof(AnimateToTargetSizeAction), 
            new PropertyMetadata(new CubicEase { EasingMode = EasingMode.EaseInOut }));
    
    protected override void Invoke(object parameter)
    {
        var target = TargetObject ?? AssociatedObject;
        if (target == null) return;
        
        // 获取当前宽度和高度
        double currentWidth = target.Width;
        double currentHeight = target.Height;
        
        // 如果当前值为 NaN 或 0，使用 ActualWidth/ActualHeight
        if (double.IsNaN(currentWidth) || currentWidth == 0)
            currentWidth = target.ActualWidth;
        if (double.IsNaN(currentHeight) || currentHeight == 0)
            currentHeight = target.ActualHeight;
        
        // 创建动画序列
        var storyboard = new Storyboard();
        
        // 动画化宽度（如果目标宽度有效且与当前值不同）
        if (!double.IsNaN(TargetWidth) && Math.Abs(TargetWidth - currentWidth) > 0.01)
        {
            var widthAnimation = CreateSecondOrderAnimation(currentWidth, TargetWidth);
            Storyboard.SetTarget(widthAnimation, target);
            Storyboard.SetTargetProperty(widthAnimation, new PropertyPath(FrameworkElement.WidthProperty));
            storyboard.Children.Add(widthAnimation);
        }
        
        // 动画化高度（如果目标高度有效且与当前值不同）
        if (!double.IsNaN(TargetHeight) && Math.Abs(TargetHeight - currentHeight) > 0.01)
        {
            var heightAnimation = CreateSecondOrderAnimation(currentHeight, TargetHeight);
            Storyboard.SetTarget(heightAnimation, target);
            Storyboard.SetTargetProperty(heightAnimation, new PropertyPath(FrameworkElement.HeightProperty));
            storyboard.Children.Add(heightAnimation);
        }
        
        // 如果至少有一个动画，则开始播放
        if (storyboard.Children.Count > 0)
        {
            storyboard.Begin(target);
        }
    }
    
    /// <summary>
    /// 创建动画（使用指定的缓动函数，默认为二阶缓动 CubicEase）
    /// </summary>
    private DoubleAnimation CreateSecondOrderAnimation(double from, double to)
    {
        var animation = new DoubleAnimation
        {
            From = from,
            To = to,
            Duration = Duration,
            // 使用指定的缓动函数（默认为 CubicEase，二阶缓动）
            EasingFunction = EasingFunction
        };
        
        return animation;
    }
}

