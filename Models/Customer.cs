namespace AgriculturalExportSystem.Models
{
    public class Customer
    {
        public int    CustomerID { get; set; }
        public int    UserID     { get; set; }
        public string Name       { get; set; } = string.Empty;
        public string Country    { get; set; } = string.Empty;
        public string Phone      { get; set; } = string.Empty;
    }
}
