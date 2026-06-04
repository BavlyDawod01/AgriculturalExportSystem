namespace AgriculturalExportSystem.Models
{
    public class Farmer
    {
        public int    FarmerID    { get; set; }
        public int    UserID      { get; set; }
        public string Name        { get; set; } = string.Empty;
        public string Phone       { get; set; } = string.Empty;
        public string ProductType { get; set; } = string.Empty;
    }
}
