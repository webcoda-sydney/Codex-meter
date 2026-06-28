using System.Windows;
using System.Windows.Controls;
using CodexMeter.ViewModels;
using CodexMeter.Models;

namespace CodexMeter.Views;

public class MeterStyleTemplateSelector : DataTemplateSelector
{
    public DataTemplate? CircularTemplate { get; set; }
    public DataTemplate? HorizontalTemplate { get; set; }
    public DataTemplate? BatteryTemplate { get; set; }

    public override DataTemplate? SelectTemplate(object item, DependencyObject container)
    {
        if (item is UsageGaugeData)
        {
            // We need to look up the tree to find the MainViewModel to get the current MeterStyle
            if (container is FrameworkElement element)
            {
                var viewModel = element.DataContext as MainViewModel;
                if (viewModel == null)
                {
                    // If we're inside an ItemsControl, the DataContext might be the item itself
                    // We can use Window.GetWindow to find the root DataContext
                    var window = Window.GetWindow(element);
                    viewModel = window?.DataContext as MainViewModel;
                }

                if (viewModel != null)
                {
                    return viewModel.MeterStyle switch
                    {
                        MeterStyle.Circular => CircularTemplate,
                        MeterStyle.Horizontal => HorizontalTemplate,
                        MeterStyle.Battery => BatteryTemplate,
                        _ => CircularTemplate
                    };
                }
            }
            return CircularTemplate;
        }
        return base.SelectTemplate(item, container);
    }
}
