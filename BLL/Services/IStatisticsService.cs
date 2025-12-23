using FreelancePlatform.BLL.DTO;
using System;

namespace FreelancePlatform.BLL.Services
{
    public interface IStatisticsService
    {
        FreelancerStatisticsDTO GetFreelancerStatistics(int freelancerId);
    }
}