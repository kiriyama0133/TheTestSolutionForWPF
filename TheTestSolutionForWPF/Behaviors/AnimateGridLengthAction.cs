using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using Microsoft.Xaml.Behaviors;

namespace TheTestSolutionForWPF.Behaviors;

public class AnimateGridLengthAction : TriggerAction<DependencyObject>
{
    public DependencyObject TargetObject
    {
        get { return (DependencyObject)GetValue(TargetObjectProperty); }
        set { SetValue(TargetObjectProperty, value); }
    }
    
    public static readonly DependencyProperty TargetObjectProperty =
        DependencyProperty.Register(nameof(TargetObject), typeof(DependencyObject), typeof(AnimateGridLengthAction), new PropertyMetadata(null));
    public double To { get; set; }
    public Duration Duration { get; set; } = new Duration(TimeSpan.FromSeconds(0.2));
    protected override void Invoke(object parameter)
    {
        var target = TargetObject ?? AssociatedObject;
        // 能够处理 ColumnDefinition 和 RowDefinition
        if (!(target is ColumnDefinition) && !(target is RowDefinition)) return;
        // 获取当前宽度/高度作为起点
        double fromValue = 0;
        if (target is ColumnDefinition col) fromValue = col.Width.Value;
        else if (target is RowDefinition row) fromValue = row.Height.Value;
        var animation = new DoubleAnimation
        {
            From = fromValue,
            To = To,
            Duration = Duration,
            EasingFunction = new ElasticEase { EasingMode = EasingMode.EaseIn, Oscillations = 3, Springiness = 0.5 }
        };
        var clock = animation.CreateClock();
            
        clock.CurrentTimeInvalidated += (s, e) =>
        {
            var currentVal = (double)clock.CurrentProgress * (To - fromValue) + fromValue;
            if (currentVal < 0) currentVal = 0;
            if (target is ColumnDefinition c)
                c.Width = new GridLength(currentVal, GridUnitType.Star); // 强制设为 Star 单位
            else if (target is RowDefinition r)
                r.Height = new GridLength(currentVal, GridUnitType.Star);
        };

        clock.Controller.Begin();
    }
}