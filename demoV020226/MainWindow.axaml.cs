using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using demoV020226.Models;

namespace demoV020226;

public partial class MainWindow : Window
{
    User LocalUser = new();
    public MainWindow()
    {
        InitializeComponent();
    }

    private void LoginButton_OnClick(object? sender, RoutedEventArgs e)
    {
        using var ctx = new DatabaseContext();
        var login = TextBoxLogin.Text;
        var password = TextBoxPassword.Text;
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            ErrorTextBox.IsVisible = true;
        }
        else
        {
            User loginUser = ctx.Users.FirstOrDefault(u => u.UserLogin == login);
            if (loginUser != null)
            {
                if (loginUser.UserPassword == password)
                {
                    LocalUser = loginUser;
                    if (LocalUser.UserRole == 3)
                    {
                        ErrorTextBox.IsVisible = false;
                        AdminWindow adminWindow = new AdminWindow(LocalUser);
                        adminWindow.ShowDialog(this);
                    }
                    else
                    {
                        ErrorTextBox.IsVisible = false;
                        ProductsWindow productsWindow = new ProductsWindow(LocalUser);
                        productsWindow.ShowDialog(this);
                    }
                }
                else
                {
                    ErrorTextBox.IsVisible = true;
                }
            } else
            {
                ErrorTextBox.IsVisible = true;
            }
        }
    }

    private void GuestButton_OnClick(object? sender, RoutedEventArgs e)
    {
        LocalUser = new ();
        ProductsWindow productsWindow = new ProductsWindow(LocalUser);
        productsWindow.ShowDialog(this);
    }
}