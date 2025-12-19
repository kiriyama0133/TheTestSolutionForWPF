using System.Windows.Media;

namespace ItemControlsSolution.Models;

public class CardItem
{
    public string Title { get; set; }
    public string Subtitle { get; set; }
    public string Initials { get; set; }
    public Brush BackgroundColor { get; set; } // 为了好看，给个颜色
}