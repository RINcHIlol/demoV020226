using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using demoV020226.Models;

namespace demoV020226;

public partial class UpdateStatusWindow : Window
{
    public WorkWithOrderWindow.OrderPresenter localOrder;
    public UpdateStatusWindow(WorkWithOrderWindow.OrderPresenter order)
    {
        InitializeComponent();
        localOrder = order;
    }

    private void UpdateStatusButton_OnClick(object? sender, RoutedEventArgs e)
    {
        using var ctx = new DatabaseContext();
        var status = TextBoxStatus.Text;
        if (string.IsNullOrWhiteSpace(status))
        {
            ErrorTextBlock.IsVisible = true;
        }
        else
        {
            var trueOrder = ctx.Orders.FirstOrDefault(o => o.OrderId == localOrder.OrderId);
            trueOrder.OrderStatus = status;
            ctx.SaveChanges();
            
            localOrder.OrderStatus = status;
            Close(localOrder);
        }
    }
    
    private void CancelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        Close(localOrder);
    }
}