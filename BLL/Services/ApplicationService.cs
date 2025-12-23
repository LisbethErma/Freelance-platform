using FreelancePlatform.BLL.Services;
using FreelancePlatform.DAL;
using FreelancePlatform.DAL.Repositories;
using System.Collections.Generic;
using System.Linq;
using FreelancePlatform.DAL.Entities;

public class ApplicationService : IApplicationService
{
    private readonly IUnitOfWork _unitOfWork;

    public ApplicationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public List<MyApplicationDTO> GetMyApplications(int freelancerId)
    {
        var applications = from a in _unitOfWork.Applications.Find(a => a.FreelancerId == freelancerId)
                           join o in _unitOfWork.Orders.GetAll()
                           on a.OrderId equals o.Id into orderJoin
                           from o in orderJoin.DefaultIfEmpty()
                           orderby a.AppliedAt descending
                           select new MyApplicationDTO
                           {
                               ApplicationId = a.Id,
                               OrderId = a.OrderId,
                               OrderTitle = o != null ? o.Title : "",
                               Budget = a.ProposedBudgetDecimal ?? 0,
                               Status = a.Status,
                               AppliedAt = a.AppliedAt,
                               Type = a.Type // Добавляем тип
                           };

        return applications.ToList();
    }

    public void ApplyToOrder(int orderId, int freelancerId, string coverLetter, int? proposedBudget)
    {
        bool alreadyApplied = _unitOfWork.Applications
            .GetAll()
            .Any(a => a.OrderId == orderId && a.FreelancerId == freelancerId);

        if (alreadyApplied)
            return;

        var application = new Application
        {
            OrderId = orderId,
            FreelancerId = freelancerId,
            CoverLetter = coverLetter,
            ProposedBudget = proposedBudget,
            Status = "pending",
            Type = "Regular" // Обычная заявка
        };

        _unitOfWork.Applications.Add(application);
        _unitOfWork.Save();
    }

    // Метод для создания приглашения
    public void CreateHireInvitation(int orderId, int freelancerId, int customerId, string message = null)
    {
        var invitation = new Application
        {
            OrderId = orderId,
            FreelancerId = freelancerId,
            CustomerId = customerId,
            Status = "InvitationSent",
            Type = "HireInvitation",
            AppliedAt = System.DateTime.Now,
            Message = message ?? "Приглашение на работу от заказчика"
        };

        _unitOfWork.Applications.Add(invitation);
        _unitOfWork.Save();
    }

    // Метод для получения приглашений
    public List<Application> GetHireInvitations(int freelancerId)
    {
        return _unitOfWork.Applications
            .Find(a => a.FreelancerId == freelancerId &&
                      a.Type == "HireInvitation" &&
                      a.Status == "InvitationSent")
            .ToList();
    }
}