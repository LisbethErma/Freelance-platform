using FreelancePlatform.BLL.Services;
using FreelancePlatform.BLL.ViewModels;
using FreelancePlatform.DAL;
using FreelancePlatform.DAL.Repositories;
using FreelancePlatform.PL.Views;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace FreelancePlatform.PL.ViewModels
{
    public class LoginViewModel : ObservableObject
    {
        private readonly UserService _userService;
        private readonly IUnitOfWork _unitOfWork;

        private string _username;
        private string _password;

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        private bool _isFreelancer = true;
        private bool _isCustomer;
        private bool _isAdmin;

        public bool IsFreelancer
        {
            get => _isFreelancer;
            set => SetProperty(ref _isFreelancer, value);
        }

        public bool IsCustomer
        {
            get => _isCustomer;
            set => SetProperty(ref _isCustomer, value);
        }

        public bool IsAdmin
        {
            get => _isAdmin;
            set => SetProperty(ref _isAdmin, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }

        public LoginViewModel()
        {
            var context = new FreelancePlatformDbContext();
            _unitOfWork = new UnitOfWork(context);
            _userService = new UserService(_unitOfWork);

            LoginCommand = new RelayCommand(Login, CanLogin);
            RegisterCommand = new RelayCommand(Register);
        }

        private bool CanLogin(object parameter)
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Password);
        }

        private void Login(object parameter)
        {
            try
            {
                int role = IsCustomer ? 1 : IsAdmin ? 2 : 0;

                var user = _userService.Authenticate(Username, Password);
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Парсим Role из string в int
                if (!int.TryParse(user.Role, out int userRole))
                {
                    MessageBox.Show("Ошибка данных пользователя", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (userRole != role)
                {
                    MessageBox.Show("Неверная роль! Выберите правильную роль.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Window newWindow = null;

                switch (role)
                {
                    case 0: // Freelancer
                        newWindow = new FreelancerMainWindow(_unitOfWork, user.Id);
                        break;
                    case 1: // Customer
                        newWindow = new CustomerMainWindow(_unitOfWork, user.Id);
                        break;
                    case 2: // Admin
                        newWindow = new AdminMainWindow(_unitOfWork);
                        break;
                }

                if (newWindow != null)
                {
                    newWindow.Show();

                    var currentWindow = Application.Current.Windows
                        .OfType<LoginWindow>()
                        .FirstOrDefault();
                    currentWindow?.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Register(object parameter)
        {
            try
            {
                // Создаем окно регистрации с передачей UnitOfWork
                var registerWindow = new RegisterWindow(_unitOfWork);
                registerWindow.Owner = Application.Current.MainWindow;
                registerWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                registerWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия окна регистрации: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Метод для сброса полей
        public void ResetFields()
        {
            Username = string.Empty;
            Password = string.Empty;
            IsFreelancer = true;
            IsCustomer = false;
            IsAdmin = false;
        }
    }
}