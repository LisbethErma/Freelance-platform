using FreelancePlatform.BLL.DTO;

namespace FreelancePlatform.BLL.Services
{
    public interface ICustomerStatisticsService
    {
        CustomerStatisticsDTO GetCustomerStatistics(int customerId);
        byte[] GenerateStatisticsReport(int customerId, ReportFormat format);
    }

    public enum ReportFormat
    {
        PDF,
        Excel,
        CSV
    }
}