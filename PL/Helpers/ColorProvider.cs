using System.Windows.Media;

namespace FreelancePlatform.PL.Helpers
{
    public static class ColorProvider
    {
        public static Brush GetStatusColor(string status)
        {
            return status switch
            {
                "New" => Brushes.Green,
                "InProgress" => Brushes.Orange,
                "Completed" => Brushes.Blue,
                "Canceled" => Brushes.Red,
                _ => Brushes.Gray
            };
        }

        public static Brush GetRoleColor(string role)
        {
            return role switch
            {
                "Admin" => Brushes.Red,
                "Customer" => Brushes.Orange,
                "Freelancer" => Brushes.Purple,
                _ => Brushes.Gray
            };
        }
    }
}
