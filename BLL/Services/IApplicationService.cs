using System.Collections.Generic;
using FreelancePlatform.DAL.Entities;

public interface IApplicationService
{
    void ApplyToOrder(int orderId, int freelancerId, string coverLetter, int? proposedBudget);
    List<MyApplicationDTO> GetMyApplications(int freelancerId);
    void CreateHireInvitation(int orderId, int freelancerId, int customerId, string message);
    List<Application> GetHireInvitations(int freelancerId);
}