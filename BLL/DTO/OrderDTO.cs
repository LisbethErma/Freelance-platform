using System;

namespace FreelancePlatform.BLL.DTO
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Budget { get; set; }
        public DateTime? Deadline { get; set; }
        public string Category { get; set; }
        public string Status { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int? FreelancerId { get; set; }
        public string FreelancerName { get; set; } // ДОБАВИТЬ ЭТО
        public DateTime? CreatedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public decimal? CustomerRating { get; set; }
        public decimal? FreelancerRating { get; set; }

        // Добавить эти свойства для отображения в UI
        public string StatusText => GetStatusText(Status);
        public string StatusColor => GetStatusColor(Status);
        public string FreelancerInfo =>
            FreelancerId.HasValue && !string.IsNullOrEmpty(FreelancerName)
                ? $"Фрилансер: {FreelancerName}"
                : "Фрилансер не назначен";

        private string GetStatusText(string status)
        {
            return status switch
            {
                "Open" => "Открыт",
                "In Progress" => "В работе",
                "Completed" => "Завершен",
                "Cancelled" => "Отменен",
                _ => "Неизвестен"
            };
        }

        private string GetStatusColor(string status)
        {
            return status switch
            {
                "Open" => "#4CAF50",      // Зеленый
                "In Progress" => "#2196F3", // Синий
                "Completed" => "#9C27B0",   // Фиолетовый
                "Cancelled" => "#F44336",   // Красный
                _ => "#9E9E9E"             // Серый
            };
        }
    }
}