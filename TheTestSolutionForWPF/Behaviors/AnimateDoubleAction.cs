using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media.Animation;
using Microsoft.Xaml.Behaviors;

namespace TheTestSolutionForWPF.Behaviors;
public class AnimationDoubleAction : TriggerAction<DependencyObject>
{
    public object TargetObject
    {
        get { return (object)GetValue(TargetObjectProperty); }
        set { SetValue(TargetObjectProperty, value); }
    }
    public static readonly DependencyProperty TargetObjectProperty =
        DependencyProperty.Register("TargetObject", typeof(object), typeof(AnimationDoubleAction)
            , new PropertyMetadata(null));
    public string PropertyName { get; set; }
    public double To { get; set; }
    public Duration Duration { get; set; } = new Duration(TimeSpan.FromSeconds(0.2));
    public DoubleAnimation Animation { get; set; }

    protected override void Invoke(object parameter)
    {
        var target = TargetObject as FrameworkElement ?? AssociatedObject as FrameworkElement;
        if (target == null || string.IsNullOrEmpty(PropertyName)) return;
        
        DoubleAnimation animToRun;
        if (this.Animation != null)
        {
            animToRun = this.Animation.Clone();
        }
        else
        {
            animToRun = new DoubleAnimation
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };
        }
        if (!double.IsNaN(this.To))
        {
            animToRun.To = this.To;
        }
        // 当 Action 设置了 Duration 时才覆盖
        if (this.Duration != default(Duration))
        {
            animToRun.Duration = this.Duration;
        }
        DependencyProperty dp = null;
        if (PropertyName == "Width" && target is FrameworkElement)
        {
            dp = FrameworkElement.WidthProperty;
        }
        else if (PropertyName == "Height" && target is FrameworkElement)
        {
            dp = FrameworkElement.HeightProperty;
        }
        else if (PropertyName == "Opacity" && target is UIElement)
        {
            dp = UIElement.OpacityProperty;
        }
        else
        {
            var descriptor = DependencyPropertyDescriptor.FromName(PropertyName, target.GetType(), target.GetType());
            if (descriptor != null)
            {
                dp = descriptor.DependencyProperty;
            }
        }
        
        if (dp != null)
        {
            target.BeginAnimation(dp, animToRun);
        }
    }
}