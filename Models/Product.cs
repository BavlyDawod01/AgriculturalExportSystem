namespace AgriculturalExportSystem.Models
{
    public class Product
    {
        public int      ProductID   { get; set; }
        public string   ProductName { get; set; } = string.Empty;
        public int      Quantity    { get; set; }
        public int      FarmerID    { get; set; }
        public DateTime DateAdded   { get; set; }
    }
}
