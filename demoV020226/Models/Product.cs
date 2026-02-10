using System;
using System.Collections.Generic;
using Avalonia.Media.Imaging;

namespace demoV020226.Models;

public partial class Product
{
    public string ProductArticleNumber { get; set; } = null!;

    public string ProductName { get; set; } = null!;

    public string ProductDescription { get; set; } = null!;

    public string ProductUnit { get; set; } = null!;

    public string ProductCategory { get; set; } = null!;

    public string? ProductPhoto { get; set; }
    public Bitmap? ParseImage => new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "products/" + ProductPhoto);

    public string ProductManufacturer { get; set; } = null!;

    public string ProductSupplier { get; set; } = null!;

    public decimal ProductCost { get; set; }

    public int? ProductMaxDiscountAmount { get; set; }

    public short? ProductDiscountAmount { get; set; }

    public int ProductQuantityInStock { get; set; }

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
}
