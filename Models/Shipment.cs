namespace AgriculturalExportSystem.Models
{
    public class Shipment
    {
        public int      ShipmentID     { get; set; }
        public int      OrderID        { get; set; }
        public string   ShipmentMethod { get; set; } = string.Empty;
        public string   Status         { get; set; } = "Pending";
        public DateTime LastUpdated    { get; set; }
    }
}
