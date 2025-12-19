using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace FluentScrollviewerSolution;

/// <summary>
/// 带有惯性滚动的自定义 ScrollViewer
/// 使用二阶缓动物理系统实现平滑的惯性滚动效果
/// </summary>
public class FluentScrollViewer : ScrollViewer
{
    // 物理参数
    private const double DampingCoefficient = 0.96; // 阻尼系数，控制速度衰减速度（0-1，越小衰减越快，增大让滚动更持久）
    private const double MinVelocity = 0.1; // 最小速度阈值，低于此值停止滚动（降低让滚动持续更久）
    private const double SpringStiffness = 0.25; // 弹性系数，控制边界反弹强度
    private const double VelocityMultiplier = 16.0; // 速度倍数，让惯性滚动更快
    
    // 滚动状态
    private double _velocityX;
    private double _velocityY;
    private bool _isScrolling;
    private long _lastAnimationTime; // 使用高精度时间戳
    
    // 鼠标/触摸状态
    private Point _lastMousePosition;
    private bool _isDragging;
    private long _lastUpdateTime; // 使用高精度时间戳
    private double _lastDeltaX;
    private double _lastDeltaY;
    
    static FluentScrollViewer()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(FluentScrollViewer), 
            new FrameworkPropertyMetadata(typeof(FluentScrollViewer)));
    }
    
    public FluentScrollViewer()
    {
        // 禁用默认的滚动行为
        this.PreviewMouseWheel += OnPreviewMouseWheel;
        this.MouseLeftButtonDown += OnMouseLeftButtonDown;
        this.MouseMove += OnMouseMove;
        this.MouseLeftButtonUp += OnMouseLeftButtonUp;
        this.MouseLeave += OnMouseLeave;
        
        // 初始化高精度时间戳
        _lastAnimationTime = Stopwatch.GetTimestamp();
        _lastUpdateTime = Stopwatch.GetTimestamp();
    }
    
    /// <summary>
    /// 拦截鼠标滚轮事件，转换为惯性滚动
    /// </summary>
    private void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        // 计算初始速度（基于滚轮增量）
        double delta = e.Delta;
        double velocity = delta * 0.5 * VelocityMultiplier; // 调整速度系数，应用速度倍数
        
        if (e.Delta > 0)
        {
            // 向上滚动
            _velocityY = -Math.Abs(velocity);
        }
        else
        {
            // 向下滚动
            _velocityY = Math.Abs(velocity);
        }
        
        // 启动惯性滚动
        StartInertialScroll();
        
        // 标记事件已处理，阻止默认滚动
        e.Handled = true;
    }
    
    /// <summary>
    /// 鼠标按下，开始拖拽
    /// </summary>
    private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left) return;
        
        _isDragging = true;
        _lastMousePosition = e.GetPosition(this);
        _lastUpdateTime = Stopwatch.GetTimestamp();
        _lastDeltaX = 0;
        _lastDeltaY = 0;
        
        // 停止惯性滚动
        StopInertialScroll();
        
        this.CaptureMouse();
        e.Handled = true;
    }
    
    /// <summary>
    /// 鼠标移动，计算拖拽速度
    /// </summary>
    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDragging) return;
        
        Point currentPosition = e.GetPosition(this);
        long currentTime = Stopwatch.GetTimestamp();
        
        // 计算时间差（秒），使用高精度时间戳
        double deltaTime = (currentTime - _lastUpdateTime) / (double)Stopwatch.Frequency;
        if (deltaTime < 0.0001) deltaTime = 0.0001; // 防止除零，使用更小的最小值
        
        // 计算位移
        double deltaX = currentPosition.X - _lastMousePosition.X;
        double deltaY = currentPosition.Y - _lastMousePosition.Y;
        
        // 计算速度（像素/秒），应用速度倍数让惯性滚动更快，不限制速度
        double rawVelocityX = (deltaX / deltaTime) * VelocityMultiplier;
        double rawVelocityY = (deltaY / deltaTime) * VelocityMultiplier;
        
        // 直接使用计算的速度，不进行平滑处理，让速度可以更快
        _velocityX = rawVelocityX;
        _velocityY = rawVelocityY;
        
        // 直接移动滚动位置
        double newOffsetX = HorizontalOffset - deltaX;
        double newOffsetY = VerticalOffset - deltaY;
        
        ScrollToHorizontalOffset(Math.Max(0, Math.Min(ScrollableWidth, newOffsetX)));
        ScrollToVerticalOffset(Math.Max(0, Math.Min(ScrollableHeight, newOffsetY)));
        
        // 更新状态
        _lastMousePosition = currentPosition;
        _lastUpdateTime = currentTime;
        _lastDeltaX = _velocityX;
        _lastDeltaY = _velocityY;
    }
    
    /// <summary>
    /// 鼠标释放，开始惯性滚动
    /// </summary>
    private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isDragging) return;
        
        _isDragging = false;
        this.ReleaseMouseCapture();
        
        // 如果速度足够大，启动惯性滚动
        if (Math.Abs(_velocityX) > MinVelocity || Math.Abs(_velocityY) > MinVelocity)
        {
            StartInertialScroll();
        }
        
        e.Handled = true;
    }
    
    /// <summary>
    /// 鼠标离开，停止拖拽
    /// </summary>
    private void OnMouseLeave(object sender, MouseEventArgs e)
    {
        if (_isDragging)
        {
            _isDragging = false;
            this.ReleaseMouseCapture();
            
            // 如果速度足够大，启动惯性滚动
            if (Math.Abs(_velocityX) > MinVelocity || Math.Abs(_velocityY) > MinVelocity)
            {
                StartInertialScroll();
            }
        }
    }
    
    /// <summary>
    /// 启动惯性滚动
    /// </summary>
    private void StartInertialScroll()
    {
        if (!_isScrolling)
        {
            _isScrolling = true;
            _lastAnimationTime = Stopwatch.GetTimestamp();
            CompositionTarget.Rendering += OnRendering;
        }
    }
    
    /// <summary>
    /// 停止惯性滚动
    /// </summary>
    private void StopInertialScroll()
    {
        if (_isScrolling)
        {
            _isScrolling = false;
            _velocityX = 0;
            _velocityY = 0;
            CompositionTarget.Rendering -= OnRendering;
        }
    }
    
    /// <summary>
    /// 渲染帧更新，实现二阶缓动物理系统（使用CompositionTarget.Rendering获得更平滑的动画）
    /// </summary>
    private void OnRendering(object? sender, EventArgs e)
    {
        if (!_isScrolling) return;
        
        long currentTime = Stopwatch.GetTimestamp();
        
        // 计算实际时间差（秒），使用高精度时间戳
        double deltaTime = (currentTime - _lastAnimationTime) / (double)Stopwatch.Frequency;
        _lastAnimationTime = currentTime;
        
        // 只限制异常大的时间步长（防止卡顿），但不限制正常的速度
        if (deltaTime > 0.1) deltaTime = 0.1; // 允许更大的时间步长，不强制限制为16ms
        if (deltaTime < 0.0001) return; // 跳过过小的步长
        
        // 获取当前滚动位置
        double currentX = HorizontalOffset;
        double currentY = VerticalOffset;
        
        // 计算新位置
        double newX = currentX + _velocityX * deltaTime;
        double newY = currentY + _velocityY * deltaTime;
        
        // 边界检测和反弹
        bool hitBoundaryX = false;
        bool hitBoundaryY = false;
        
        if (newX < 0)
        {
            newX = 0;
            hitBoundaryX = true;
        }
        else if (newX > ScrollableWidth)
        {
            newX = ScrollableWidth;
            hitBoundaryX = true;
        }
        
        if (newY < 0)
        {
            newY = 0;
            hitBoundaryY = true;
        }
        else if (newY > ScrollableHeight)
        {
            newY = ScrollableHeight;
            hitBoundaryY = true;
        }
        
        // 应用边界反弹（弹性效果）
        if (hitBoundaryX)
        {
            _velocityX = -_velocityX * SpringStiffness; // 反弹并衰减
        }
        
        if (hitBoundaryY)
        {
            _velocityY = -_velocityY * SpringStiffness; // 反弹并衰减
        }
        
        // 应用阻尼（速度衰减）
        _velocityX *= DampingCoefficient;
        _velocityY *= DampingCoefficient;
        
        // 更新滚动位置
        ScrollToHorizontalOffset(newX);
        ScrollToVerticalOffset(newY);
        
        // 检查是否应该停止滚动
        if (Math.Abs(_velocityX) < MinVelocity && Math.Abs(_velocityY) < MinVelocity)
        {
            StopInertialScroll();
        }
    }
    
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        
        // 如果尺寸改变时正在滚动，可能需要调整位置
        if (_isScrolling)
        {
            double newX = Math.Max(0, Math.Min(ScrollableWidth, HorizontalOffset));
            double newY = Math.Max(0, Math.Min(ScrollableHeight, VerticalOffset));
            ScrollToHorizontalOffset(newX);
            ScrollToVerticalOffset(newY);
        }
    }
}

