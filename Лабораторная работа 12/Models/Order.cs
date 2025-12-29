namespace Лабораторная_работа_12.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string Description { get; set; } = string.Empty;
        public double Price { get; set; }
    }
}
