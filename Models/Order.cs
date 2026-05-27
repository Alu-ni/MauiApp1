namespace MauiApp1.Models
{
    public class OrderItem
    {
        public string Title { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
    }

    public class OrderStage
    {
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = "LightGray";
    }

    public class Order
    {
        public List<OrderItem> Items { get; set; } = new();
        public string Status { get; set; } = "No Order";
        public List<OrderStage> Stages { get; set; } = new();
        public bool HasItems => Items?.Any() ?? false;
    }
}