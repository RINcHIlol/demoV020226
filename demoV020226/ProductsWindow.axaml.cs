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

public partial class ProductsWindow : Window
{
    private User LocalUser = new();
    ObservableCollection<Product> products = new ObservableCollection<Product>();
    List<Product> dataSourceProducts = new List<Product>();
    ObservableCollection<ProductForOrder> productsForOrder = new ObservableCollection<ProductForOrder>();
    public ProductsWindow()
    {
        InitializeComponent();
        productsForOrder.CollectionChanged += ProductsForOrder_CollectionChanged;
        FioTextBlock.Text = "Guest";
    }

    public ProductsWindow(User? localUser)
    {
        InitializeComponent();
        productsForOrder.CollectionChanged += ProductsForOrder_CollectionChanged;
        LocalUser = localUser;
        if (LocalUser.UserFio.Length != 2)
        {
            FioTextBlock.Text = LocalUser.UserFio;
        }
        if (LocalUser.UserRole == 2 || LocalUser.UserRole == 3)
        {
            WorkWithOrderButton.IsVisible = true;
        }
        using var ctx = new DatabaseContext();
        dataSourceProducts = ctx.Products.ToList();
        ProductsListBox.ItemsSource = products;
        Display();
    }

    public void Display()
    {
        var temp = dataSourceProducts;
        var allProducts = temp.Count.ToString();
        products.Clear();

        if (!string.IsNullOrEmpty(SearchTextBox.Text))
        {
            var search = SearchTextBox.Text;
            temp = temp.Where(t => IsContains(search, t.ProductName)).ToList();
        }

        switch (SortComboBox.SelectedIndex)
        {
            case 1: temp = temp.Where(t => t.ProductDiscountAmount > 0 && t.ProductDiscountAmount < 10).ToList(); break;
            case 0: temp = temp; break;
            case 2: temp = temp.Where(t => t.ProductDiscountAmount > 10 && t.ProductDiscountAmount < 15).ToList(); break;
            case 3: temp = temp.Where(t => t.ProductDiscountAmount > 15).ToList(); break;
        }

        switch (FilerComboBox.SelectedIndex)
        {
            case 1: temp = temp.OrderByDescending(t => t.ProductCost).ToList(); break;
            case 0: temp = temp; break;
            case 2: temp = temp.OrderBy(t => t.ProductCost).ToList(); break;
        }
        
        foreach (var product in temp)
        {
            products.Add(product);
        }
        var productsCount = products.Count.ToString();
        
        CountTextBlock.Text = $"{productsCount} из {allProducts}";
    }

    private void BackButton_OnClick(object? sender, RoutedEventArgs e)
    {
        WorkWithOrderButton.IsVisible = false;
        Close();
    }

    private void FilerComboBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Display();
    }

    private void SortComboBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Display();
    }

    public bool IsContains(string search, string title)
    {
        search = search.ToLower();
        title = title.ToLower();
        return title.Contains(search);
    }

    private void SearchTextBox_OnTextChanging(object? sender, TextChangingEventArgs e)
    {
        Display();
    }

    private void AddMenuItem_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ProductsListBox.SelectedItem is Product product)
        {
            var existing = productsForOrder.FirstOrDefault(p => p.Product == product);
            if (existing != null)
            {
                existing.Count++;
            }
            else
            {
                productsForOrder.Add(new ProductForOrder() { Product = product, Count = 1 });
            }
        }
    }
    
    private async void OrderButton_OnClick(object? sender, RoutedEventArgs e)
    {
        AddOrderWindow addOrderWindow = new AddOrderWindow(productsForOrder, LocalUser);
        await addOrderWindow.ShowDialog(this);
    }
    
    private void ProductsForOrder_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        OrderButton.IsVisible = productsForOrder.Count > 0;
    }

    private void WorkWithOrderButton_OnClick(object? sender, RoutedEventArgs e)
    {
        WorkWithOrderWindow workWithOrderButton = new WorkWithOrderWindow(LocalUser);
        workWithOrderButton.ShowDialog(this);
    }
}