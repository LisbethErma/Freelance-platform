using FreelancePlatform.DAL;
using FreelancePlatform.DAL.Repositories;
using System.Windows;

namespace FreelancePlatform.PL.Views
{
    public partial class AdminMainWindow : Window
    {
        private int _currentUserId;
        private readonly IUnitOfWork _unitOfWork;

        // Конструктор без параметров
        public AdminMainWindow() : this(new UnitOfWork(new FreelancePlatformDbContext()))
        {
        }

        // Конструктор с параметрами
        public AdminMainWindow(IUnitOfWork unitOfWork)
        {
            InitializeComponent();
            _unitOfWork = unitOfWork;
            LoadData();
        }

        private void LoadData()
        {
            // Реализуйте загрузку данных для администратора
            // Например:
            // var users = _unitOfWork.Users.GetAll();
            // var orders = _unitOfWork.Orders.GetAll();
        }
    }
}