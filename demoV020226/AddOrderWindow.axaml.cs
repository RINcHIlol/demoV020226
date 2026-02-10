using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using demoV020226.Models;

namespace demoV020226;

public partial class AddOrderWindow : Window
{
    ObservableCollection<ProductForOrder> productsForOrder;
    List<string> pickupPoints;
    public User user;
    public AddOrderWindow()
    {
        InitializeComponent();
    }
    public AddOrderWindow(ObservableCollection<ProductForOrder> products, User localUser)
    {
        using var ctx = new DatabaseContext();
        InitializeComponent();
        user = localUser;
        if (user.UserFio.Length != 2)
        {
            FioTextBlock.IsVisible = true;
            FioTextBlock.Text = user.UserFio;
        }
        pickupPoints = ctx.PickupPoints.Select(pp => pp.PickupPointAddress).ToList();
        PPComboBox.ItemsSource = pickupPoints;
        productsForOrder = products;
        ProductsListBox.ItemsSource = productsForOrder;
    }

    private void BackButton_OnClick(object? sender, RoutedEventArgs e)
    {
        FioTextBlock.IsVisible = false;
        Close();
    }

    private void OrderButton_OnClick(object? sender, RoutedEventArgs e)
    {
        int? userId;
        int ppId;
        int orderId;
        using var ctx = new DatabaseContext(); 
        if (PPComboBox.SelectedItem is string ppStr)
        {
            ppId = ctx.PickupPoints.FirstOrDefault(p => p.PickupPointAddress == ppStr).PickupPointId;
        }
        else
        {
            ErrorTextBlock.Text = "Выберите пункт выдачи";
            ErrorTextBlock.IsVisible = true;
            return;
        }

        if (user.UserId != 0)
        {
            userId = user.UserId;
        }
        else
        {
            userId = null;
        }
        
        var orderCode = DateTime.Now.ToString("HHmmssfff");
        
        orderId = ctx.Orders.Max(o => o.OrderId) + 1;
        
        var order = new Order()
        {
            OrderId = orderId,
            OrderStatus = "Новый",
            OrderClient = userId,
            OrderOrderDate = DateTime.Now,
            OrderDeliveryDate = DateTime.Now.AddDays(4),
            OrderPickupPoint = ppId,
            OrderCode = int.Parse(orderCode),
        };
        
        ctx.Orders.Add(order);
        ctx.SaveChanges();

        foreach (var product in productsForOrder)
        {
            var orderProduct = new OrderProduct()
            {
                OrderId = orderId,
                ProductArticleNumber = product.Product.ProductArticleNumber,
                ProductCount = product.Count
            };
            ctx.OrderProducts.Add(orderProduct);
            ctx.SaveChanges();
        }
        Close();
    }

    private void MinusButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.DataContext is ProductForOrder item)
        {
            if (item.Count > 0) item.Count--;
            if (item.Count == 0)
            {
                productsForOrder.Remove(item);
            }
        }
    }

    private void PlusButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.DataContext is ProductForOrder item)
        {
            item.Count++;
        }
    }
}