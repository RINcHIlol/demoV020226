using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using demoV020226.Models;

namespace demoV020226;

public partial class UpdateDeliveryDateWindow : Window
{
    public WorkWithOrderWindow.OrderPresenter localOrder;
    public UpdateDeliveryDateWindow(WorkWithOrderWindow.OrderPresenter order)
    {
        InitializeComponent();
        localOrder = order;
    }

    private void UpdateStatusButton_OnClick(object? sender, RoutedEventArgs e)
    {
        DateTime OrderDeliveryDate = new DateTime();
        using var ctx = new DatabaseContext();
        var date = DeliveryDatePicker.SelectedDate;
        var time = DeliveryTimePicker.SelectedTime;

        if (date.HasValue && time.HasValue)
        {
            OrderDeliveryDate = date.Value.Date + time.Value;
        }
        else
        {
          ErrorTextBlock.IsVisible = true;  
        }
        var trueOrder = ctx.Orders.FirstOrDefault(o => o.OrderId == localOrder.OrderId); 
        trueOrder.OrderDeliveryDate = OrderDeliveryDate; 
        ctx.SaveChanges();
        localOrder.OrderDeliveryDate = OrderDeliveryDate;
        Close(localOrder);
    }
    
    private void CancelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        Close(localOrder);
    }
}