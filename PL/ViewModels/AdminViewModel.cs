using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using FreelancePlatform.PL.Helpers;

namespace FreelancePlatform.BLL.ViewModels
{
    public class AdminViewModel : ObservableObject
    {
        public ObservableCollection<OrderItem> Orders { get; set; }
        public ObservableCollection<UserItem> Users { get; set; }

        public ICommand LoadDataCommand { get; }
        public ICommand DeleteOrderCommand { get; }
        public ICommand BlockUserCommand { get; }
        public ICommand GenerateReportCommand { get; }

        public AdminViewModel()
        {
            Orders = new ObservableCollection<OrderItem>();
            Users = new ObservableCollection<UserItem>();

            LoadDataCommand = new RelayCommand(ExecuteLoadData);
            DeleteOrderCommand = new RelayCommand(ExecuteDeleteOrder);
            BlockUserCommand = new RelayCommand(ExecuteBlockUser);
            GenerateReportCommand = new RelayCommand(ExecuteGenerateReport);

            // Тестовые данные
            Orders.Add(new OrderItem
            {
                Id = 1,
                Title = "Разработка сайта",
                Budget = 25000,
                CustomerName = "Иван Заказчиков",
                FreelancerName = "Петр Разработчиков",
                Status = "New",
                CreatedAt = "01.12.2024"
            });

            Users.Add(new UserItem
            {
                Id = 1,
                FullName = "Петр Разработчиков",
                Username = "freelancer1",
                Email = "freelancer1@mail.com",
                Role = "Freelancer",
                Status = "Active",
                Rating = 4.8,
                Specialization = "Веб-разработка"
            });
        }

        private void ExecuteLoadData(object parameter) { }
        private void ExecuteDeleteOrder(object parameter) { }
        private void ExecuteBlockUser(object parameter) { }
        private void ExecuteGenerateReport(object parameter)
        {
            MessageBox.Show("Отчет сформирован", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    // Классы для Orders и Users
    public class OrderItem : ObservableObject
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public double Budget { get; set; }
        public string CustomerName { get; set; }
        public string FreelancerName { get; set; }
        public string Status { get; set; }
        public string CreatedAt { get; set; }

        // Цвет для DataGrid
        public Brush StatusColor => FreelancePlatform.PL.Helpers.ColorProvider.GetStatusColor(Status);
    }

    public class UserItem : ObservableObject
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public double Rating { get; set; }
        public string Specialization { get; set; }

        public Brush RoleColor => FreelancePlatform.PL.Helpers.ColorProvider.GetRoleColor(Role);
    }

}
