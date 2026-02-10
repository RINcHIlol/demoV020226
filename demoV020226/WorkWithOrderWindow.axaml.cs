using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using demoV020226.Models;
using Microsoft.EntityFrameworkCore;

namespace demoV020226;

public partial class WorkWithOrderWindow : Window
{
    List<OrderPresenter> dataSourceOrders = new List<OrderPresenter>();
    ObservableCollection<OrderPresenter> orders = new ObservableCollection<OrderPresenter>();

    public WorkWithOrderWindow()
    {
        InitializeComponent();
    }
    public WorkWithOrderWindow(User user)
    {
        using var ctx = new DatabaseContext();
        InitializeComponent();
        dataSourceOrders = ctx.Orders
            .Include(o => o.OrderClientNavigation)
            .Include(o => o.OrderProducts)
            .ThenInclude(op => op.ProductArticleNumberNavigation)
            .Select(o => new OrderPresenter
            {
                OrderId = o.OrderId,
                OrderStatus = o.OrderStatus,
                OrderOrderDate = o.OrderOrderDate,
                OrderDeliveryDate = o.OrderDeliveryDate,
                OrderPickupPoint = o.OrderPickupPoint,
                OrderCode = o.OrderCode,
                user = o.OrderClientNavigation,
                products = o.OrderProducts.Select(op => op.ProductArticleNumberNavigation).ToList()
            })
            .ToList();
        OrdersListBox.ItemsSource = orders;
        Display();
    }

    private void BackButton_OnClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    public void Display()
    {
        var temp = dataSourceOrders;
        orders.Clear();
        foreach (var order in temp)
        {
            orders.Add(order);
        }
    }

    public class OrderPresenter
    {
        public int OrderId { get; set; }
        public string OrderStatus { get; set; } = null!;
        public User? user { get; set; }
        public List<Product> products { get; set; } = new List<Product>();
        public DateTime OrderOrderDate { get; set; }
        public DateTime OrderDeliveryDate { get; set; }
        public int OrderPickupPoint { get; set; }
        public int OrderCode { get; set; }
    }

    private async void UpdateStatusMenuItem_OnClick(object? sender, RoutedEventArgs e)
    {
        if (OrdersListBox.SelectedItem is OrderPresenter order)
        {
            UpdateStatusWindow updateStatusWindow = new UpdateStatusWindow(order);
            var newOrder = await updateStatusWindow.ShowDialog<OrderPresenter>(this);
            
            
            if (newOrder != null)
            {
                int index = orders.IndexOf(order);

                if (index != -1)
                {
                    orders[index] = newOrder;
                }
            }
        }
    }
    
    private async void UpdateDeliveryMenuItem_OnClick(object? sender, RoutedEventArgs e)
    {
        if (OrdersListBox.SelectedItem is OrderPresenter order)
        {
            UpdateDeliveryDateWindow updateDeliveryDateWindow = new UpdateDeliveryDateWindow(order);
            var newOrder = await updateDeliveryDateWindow.ShowDialog<OrderPresenter>(this);
            
            
            if (newOrder != null)
            {
                int index = orders.IndexOf(order);

                if (index != -1)
                {
                    orders[index] = newOrder;
                }
            }
        }
    }
}