using AgriculturalExportSystem.Models;

namespace AgriculturalExportSystem.Forms
{
    public static class SessionManager
    {
        public static User? CurrentUser { get; set; }
        public static int LinkedFarmerID { get; set; }
        public static int LinkedCustomerID { get; set; }

        public static void Clear()
        {
            CurrentUser      = null;
            LinkedFarmerID   = 0;
            LinkedCustomerID = 0;
        }

        public static string Role     => CurrentUser?.Role     ?? string.Empty;
        public static string FullName => CurrentUser?.FullName ?? string.Empty;
    }
}
