namespace demoV020226.Models;

using System.ComponentModel;
using demoV020226.Models;

public class ProductForOrder : INotifyPropertyChanged
{
    private Product product;
    private int count;

    public Product Product
    {
        get => product;
        set
        {
            if (product != value)
            {
                product = value;
                OnPropertyChanged(nameof(Product));
            }
        }
    }

    public int Count
    {
        get => count;
        set
        {
            if (count != value)
            {
                count = value;
                OnPropertyChanged(nameof(Count));
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}