using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace TheTestSolutionForWPF.Views;
public class ContentWrapper : ContentControl
{
    public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register(
        nameof(IsActive), typeof(bool), typeof(ContentWrapper), new PropertyMetadata(true, OnIsActiveChanged));
    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }
    public ContentWrapper() 
    {
        this.Background = Brushes.Transparent;
        var group = new TransformGroup();
        group.Children.Add(new ScaleTransform(1, 1));
        group.Children.Add(new TranslateTransform(0, 0));
        this.RenderTransform = group;
        this.RenderTransformOrigin = new Point(0.5, 0.5); // 从中心缩放
    }
    private static void OnIsActiveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (ContentWrapper)d;
        bool newValue = (bool)e.NewValue;
        if (newValue)
        {
            control.AnimateIn();
        }
        else
        {
            control.AnimateOut();
        }
    }
    private void AnimateIn()
        {
            this.Visibility = Visibility.Visible;
            var springEase = new ElasticEase 
            { 
                Oscillations = 1, 
                Springiness = 5 
            };
            var scaleAnim = new DoubleAnimation(0.8, 1.0, TimeSpan.FromSeconds(0.8))
            {
                EasingFunction = springEase
            };
            var opacityAnim = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.3));
            var transformGroup = this.RenderTransform as TransformGroup;
            var scaleTransform = transformGroup.Children[0] as ScaleTransform;
            scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
            scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
            this.BeginAnimation(UIElement.OpacityProperty, opacityAnim);
        }
        private void AnimateOut()
        {
            var smoothEase = new QuadraticEase { EasingMode = EasingMode.EaseOut };
            var scaleAnim = new DoubleAnimation(1.0, 0.9, TimeSpan.FromSeconds(0.3))
            {
                EasingFunction = smoothEase
            };
            var opacityAnim = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.2));
            opacityAnim.Completed += (s, e) => 
            {
                if (!this.IsActive) 
                {
                    this.Visibility = Visibility.Collapsed;
                }
            };
            var transformGroup = this.RenderTransform as TransformGroup;
            var scaleTransform = transformGroup.Children[0] as ScaleTransform;
            scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
            scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
            this.BeginAnimation(UIElement.OpacityProperty, opacityAnim);
        }
}