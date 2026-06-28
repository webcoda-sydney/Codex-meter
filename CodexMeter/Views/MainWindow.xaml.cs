using System;
using System.Windows;
using System.Windows.Input;
using CodexMeter.ViewModels;

namespace CodexMeter.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        ResetPosition();
    }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    public void ResetPosition()
    {
        var workArea = SystemParameters.WorkArea;
        // Position at bottom right with 18px margin
        Left = workArea.Right - Width - 18;
        Top = workArea.Bottom - Height - 18;
    }

    private void ResetPositionButton_Click(object sender, RoutedEventArgs e)
    {
        ResetPosition();
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void HideButton_Click(object sender, RoutedEventArgs e)
    {
        Hide();
    }
}
