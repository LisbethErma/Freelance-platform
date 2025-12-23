using FreelancePlatform.BLL.Services;
using FreelancePlatform.DAL;
using FreelancePlatform.DAL.Repositories;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace FreelancePlatform.PL.Views
{
    public partial class MyApplicationsWindow : Window
    {
        private readonly IApplicationService _applicationService;
        private readonly int _userId;

        public MyApplicationsWindow(IUnitOfWork unitOfWork, int userId)
        {
            InitializeComponent();

            _userId = userId;
            _applicationService = new ApplicationService(unitOfWork);

            LoadApplications();
        }

        private void LoadApplications()
        {
            try
            {
                var applications = _applicationService.GetMyApplications(_userId);
                ApplicationsListBox.ItemsSource = applications;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки откликов:\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
