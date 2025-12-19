using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ItemControlsSolution;

public class StaggeredItemsControl : ItemsControl
{
    public TimeSpan StaggerInterval
    {
        get => (TimeSpan)GetValue(StaggerIntervalProperty);
        set => SetValue(StaggerIntervalProperty, value);
    }
    public static readonly DependencyProperty StaggerIntervalProperty =
        DependencyProperty.Register(nameof(StaggerInterval), typeof(TimeSpan), typeof(StaggeredItemsControl), 
            new PropertyMetadata(TimeSpan.FromMilliseconds(50)));

    public static readonly DependencyProperty AnimationDurationProperty =
        DependencyProperty.Register(nameof(AnimationDuration), typeof(TimeSpan), typeof(StaggeredItemsControl), 
            new PropertyMetadata(TimeSpan.FromMilliseconds(500)));
    public TimeSpan AnimationDuration
    {
        get => (TimeSpan)GetValue(AnimationDurationProperty);
        set => SetValue(AnimationDurationProperty, value);
    }
    
    private long _lastPrepareTick = 0;
    private int _currentBatchIndex = 0;
    private const long BatchThresholdTicks = 100 * 10000; // 100ms 阈值

    static StaggeredItemsControl()
    {
        // 告诉 WPF 去 Themes/Generic.xaml 找默认样式
        DefaultStyleKeyProperty.OverrideMetadata(typeof(StaggeredItemsControl), 
            new FrameworkPropertyMetadata(typeof(StaggeredItemsControl)));
    }
    
    protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
    {
        base.PrepareContainerForItemOverride(element, item);
        // 只有 FrameworkElement 才能做动画 (ContentPresenter 或 ListBoxItem)
        if (element is FrameworkElement container)
        {
            // A. 批次检测算法
            long now = DateTime.Now.Ticks;
            // 如果这次生成距离上次生成 < 100ms，视为同一批
            if (now - _lastPrepareTick < BatchThresholdTicks)
            {
                _currentBatchIndex++;
            }
            else
            {
                // 否则视为新的一波操作（例如用户直接拖动滚动条到了新位置）
                // 重置计数器，让这批的第一个元素立即显示
                _currentBatchIndex = 0;
            }
            _lastPrepareTick = now;
            // B. 计算延迟
            var delay = TimeSpan.FromTicks(StaggerInterval.Ticks * _currentBatchIndex);
            // C. 播放入场动画
            PlayEntranceAnimation(container, delay);
        }
    }
                                 
    private void PlayEntranceAnimation(FrameworkElement container, TimeSpan beginTime)
    {
        // 容器可能是从回收站捡回来的，它可能还保持着 Opacity=1 或 Transform=0
        // 必须强制把它打回“未显示”的原型
        container.Opacity = 0; 
        // 确保有位移变换对象
        if (!(container.RenderTransform is TranslateTransform))
        {
            container.RenderTransform = new TranslateTransform(0, 50);
        }
        var translate = (TranslateTransform)container.RenderTransform;
        translate.Y = 50; // 初始位置：下方 50px
        // 1. 透明度动画 (0 -> 1)
        var opacityAnim = new DoubleAnimation
        {
            To = 1,
            Duration = AnimationDuration,
            BeginTime = beginTime, // 注入延迟
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        // 2. 位移动画 (50 -> 0)
        var moveAnim = new DoubleAnimation
        {
            To = 0,
            Duration = AnimationDuration,
            BeginTime = beginTime, // 注入延迟
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        // 使用 BeginAnimation 可以自动覆盖之前的动画，比较安全
        container.BeginAnimation(UIElement.OpacityProperty, opacityAnim);
        translate.BeginAnimation(TranslateTransform.YProperty, moveAnim);
    }
    
}