using System.Collections.ObjectModel;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using ItemControlsSolution.Models;

namespace ItemControlsSolution;

public partial class MainViewModel : ObservableObject
{
    public ObservableCollection<CardItem> MyBigList { get; set; }
    private void GenerateData()
    {
        var rand = new Random();
        for (int i = 0; i < 10000; i++)
        {
            byte r = (byte)rand.Next(100, 255);
            byte g = (byte)rand.Next(100, 255);
            byte b = (byte)rand.Next(100, 255);
            MyBigList.Add(new CardItem
            {
                Title = $"Card Item #{i}",
                Subtitle = $"This is the description for item {i}",
                Initials = i.ToString(),
                BackgroundColor = new SolidColorBrush(Color.FromRgb(r, g, b))
            });
        }
    }
    public MainViewModel()
    {
        MyBigList = new ObservableCollection<CardItem>();
        GenerateData();
    }
}