using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using demoV020226.Models;

namespace demoV020226;

public partial class AdminWindow : Window
{
    public AdminWindow(User localUser)
    {
        InitializeComponent();
    }
}