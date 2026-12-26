using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Madada.Views;

public partial class MainView : UserControl
{
    private static readonly IBrush ActiveColor = SolidColorBrush.Parse("#C6FF00");
    private static readonly IBrush InactiveColor = SolidColorBrush.Parse("#8E8E93");

    public MainView()
    {
        InitializeComponent();

        // Вот эти 3 строчки оживляют нижние кнопки
        BtnToday.Click += OnTodayClick;
        BtnArena.Click += OnArenaClick;
        BtnProfile.Click += OnProfileClick;
    }

    private void OnTodayClick(object? sender, RoutedEventArgs e) => SwitchTab(0);
    private void OnArenaClick(object? sender, RoutedEventArgs e) => SwitchTab(1);
    private void OnProfileClick(object? sender, RoutedEventArgs e) => SwitchTab(2);

    private void SwitchTab(int tabIndex)
    {
        TodayScreen.IsVisible = tabIndex == 0;
        ArenaScreen.IsVisible = tabIndex == 1;
        ProfileScreen.IsVisible = tabIndex == 2;

        BtnToday.Foreground = tabIndex == 0 ? ActiveColor : InactiveColor;
        BtnArena.Foreground = tabIndex == 1 ? ActiveColor : InactiveColor;
        BtnProfile.Foreground = tabIndex == 2 ? ActiveColor : InactiveColor;
    }
}