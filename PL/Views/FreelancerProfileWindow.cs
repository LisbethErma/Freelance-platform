using FreelancePlatform.BLL.DTO;
using FreelancePlatform.BLL.Services;
using FreelancePlatform.DAL;
using FreelancePlatform.DAL.Repositories;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FreelancePlatform.PL.Views
{
    public partial class FreelancerProfileWindow : Window
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;
        private readonly int _userId;
        private UserDTO _user;
        private UserDTO _originalUser; // Для хранения оригинальных данных при отмене
        private bool _isEditMode = false;

        public FreelancerProfileWindow(IUnitOfWork unitOfWork, int userId)
        {
            InitializeComponent();

            _unitOfWork = unitOfWork;
            _userId = userId;
            _userService = new UserService(_unitOfWork);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProfile();
        }

        private void LoadProfile()
        {
            try
            {
                _user = _userService.GetUserById(_userId);

                if (_user == null)
                {
                    ShowErrorMessage("Пользователь не найден");
                    Close();
                    return;
                }

                _originalUser = new UserDTO
                {
                    Id = _user.Id,
                    FullName = _user.FullName,
                    Email = _user.Email,
                    Description = _user.Description,
                    PortfolioLink = _user.PortfolioLink
                };

                // Заголовок профиля
                UserNameText.Text = string.IsNullOrWhiteSpace(_user.FullName)
                    ? _user.Username
                    : _user.FullName;

                UserTitleText.Text = string.IsNullOrWhiteSpace(_user.Description)
                    ? "Фрилансер"
                    : _user.Description;

                UserStatsText.Text =
                    $"Проектов: {_user.CompletedOrdersCount} | " +
                    $"Рейтинг: {_user.Rating:F1} | " +
                    $"Откликов: {_user.ResponsesCount}";

                // Основная информация
                UsernameTextBlock.Text = _user.Username;
                FullNameTextBox.Text = _user.FullName ?? "";
                EmailTextBox.Text = _user.Email ?? "";
                DescriptionTextBox.Text = _user.Description ?? "";
                PortfolioLinkTextBox.Text = _user.PortfolioLink ?? "";

                // Статистика
                RatingTextBlock.Text = _user.Rating.ToString("F1");
                CompletedOrdersText.Text = _user.CompletedOrdersCount.ToString();
                ResponsesText.Text = _user.ResponsesCount.ToString();

                // Дата регистрации
                RegistrationDateText.Text = _user.RegistrationDate.HasValue
                    ? _user.RegistrationDate.Value.ToString("dd.MM.yyyy")
                    : "—";

                // Последняя активность
                LastActivityText.Text = _user.LastActivity.HasValue
                    ? _user.LastActivity.Value.ToString("dd.MM.yyyy HH:mm")
                    : "—";

                decimal balanceRub = _user.Balance / 100m; // Конвертируем копейки в рубли
                BalanceText.Text = $"{balanceRub:F2} ₽";

                Console.WriteLine($"Профиль загружен. Баланс: {balanceRub:F2} руб. ({_user.Balance} коп.)");

                UpdateLastActivity();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Ошибка загрузки профиля: {ex.Message}");
            }
        }

        private void UpdateLastActivity()
        {
            try
            {
                var userEntity = _unitOfWork.Users.Get(_userId);
                if (userEntity != null)
                {
                    userEntity.LastActivity = DateTime.Now;
                    _unitOfWork.Users.Update(userEntity);
                    _unitOfWork.Save();
                }
            }
            catch (Exception)
            {
                // Игнорируем ошибку обновления LastActivity
            }
        }

        private void EditModeButton_Click(object sender, RoutedEventArgs e)
        {
            EnableEditMode();
        }

        private void EnableEditMode()
        {
            _isEditMode = true;

            // Показываем кнопки редактирования полей
            EditFullNameButton.Visibility = Visibility.Visible;
            EditEmailButton.Visibility = Visibility.Visible;
            EditDescriptionButton.Visibility = Visibility.Visible;
            EditPortfolioButton.Visibility = Visibility.Visible;

            // Показываем панель сохранения/отмены
            SaveCancelPanel.Visibility = Visibility.Visible;
            EditModeButton.Visibility = Visibility.Collapsed;

            // Разрешаем редактирование всех полей
            EnableAllFields();

            ShowInfoMessage("Режим редактирования включен");
        }

        private void DisableEditMode()
        {
            _isEditMode = false;

            // Скрываем кнопки редактирования полей
            EditFullNameButton.Visibility = Visibility.Collapsed;
            EditEmailButton.Visibility = Visibility.Collapsed;
            EditDescriptionButton.Visibility = Visibility.Collapsed;
            EditPortfolioButton.Visibility = Visibility.Collapsed;

            // Скрываем панель сохранения/отмены
            SaveCancelPanel.Visibility = Visibility.Collapsed;
            EditModeButton.Visibility = Visibility.Visible;

            // Запрещаем редактирование всех полей
            DisableAllFields();
        }

        private void EnableAllFields()
        {
            FullNameTextBox.IsEnabled = true;
            EmailTextBox.IsEnabled = true;
            DescriptionTextBox.IsEnabled = true;
            PortfolioLinkTextBox.IsEnabled = true;
        }

        private void DisableAllFields()
        {
            FullNameTextBox.IsEnabled = false;
            EmailTextBox.IsEnabled = false;
            DescriptionTextBox.IsEnabled = false;
            PortfolioLinkTextBox.IsEnabled = false;
        }

        private void EditFieldButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                var fieldName = button.Tag as string;

                // Автоматически фокусируемся на соответствующем поле
                switch (fieldName)
                {
                    case "FullName":
                        FullNameTextBox.Focus();
                        FullNameTextBox.SelectAll();
                        break;
                    case "Email":
                        EmailTextBox.Focus();
                        EmailTextBox.SelectAll();
                        break;
                    case "Description":
                        DescriptionTextBox.Focus();
                        DescriptionTextBox.SelectAll();
                        break;
                    case "Portfolio":
                        PortfolioLinkTextBox.Focus();
                        PortfolioLinkTextBox.SelectAll();
                        break;
                }
            }
        }

        // ===================== СОХРАНЕНИЕ ДАННЫХ =====================

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Console.WriteLine("=== НАЧАЛО СОХРАНЕНИЯ ===");

                // Валидация данных
                if (!ValidateData())
                {
                    Console.WriteLine("Валидация не пройдена");
                    return;
                }

                Console.WriteLine($"Данные до сохранения:");
                Console.WriteLine($"  FullName: '{_user.FullName}' -> '{FullNameTextBox.Text.Trim()}'");
                Console.WriteLine($"  Email: '{_user.Email}' -> '{EmailTextBox.Text.Trim()}'");
                Console.WriteLine($"  Description: '{_user.Description}' -> '{DescriptionTextBox.Text.Trim()}'");
                Console.WriteLine($"  PortfolioLink: '{_user.PortfolioLink}' -> '{PortfolioLinkTextBox.Text.Trim()}'");

                // Обновляем DTO из полей ввода
                _user.FullName = FullNameTextBox.Text.Trim();
                _user.Email = EmailTextBox.Text.Trim();
                _user.Description = DescriptionTextBox.Text.Trim();
                _user.PortfolioLink = PortfolioLinkTextBox.Text.Trim();

                Console.WriteLine("Вызываем _userService.UpdateUser...");

                // Сохраняем в БД через UserService
                _userService.UpdateUser(_user);

                Console.WriteLine("Метод UpdateUser выполнен успешно");

                // Обновляем оригинальные данные
                _originalUser.FullName = _user.FullName;
                _originalUser.Email = _user.Email;
                _originalUser.Description = _user.Description;
                _originalUser.PortfolioLink = _user.PortfolioLink;

                // Обновляем отображение
                UserNameText.Text = string.IsNullOrWhiteSpace(_user.FullName)
                    ? _user.Username
                    : _user.FullName;
                UserTitleText.Text = string.IsNullOrWhiteSpace(_user.Description)
                    ? "Фрилансер"
                    : _user.Description;

                // Выходим из режима редактирования
                DisableEditMode();

                Console.WriteLine("=== СОХРАНЕНИЕ УСПЕШНО ===");

                ShowSuccessMessage("Изменения успешно сохранены!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"=== ОШИБКА СОХРАНЕНИЯ ===");
                Console.WriteLine($"Сообщение: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Внутреннее исключение: {ex.InnerException.Message}");
                }

                ShowErrorMessage($"Ошибка сохранения: {ex.Message}");
            }
        }

        private bool ValidateData()
        {
            // Проверка email
            string email = EmailTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(email) && !IsValidEmail(email))
            {
                ShowErrorMessage("Некорректный формат email");
                EmailTextBox.Focus();
                return false;
            }

            // Проверка ссылки на портфолио
            string portfolio = PortfolioLinkTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(portfolio) &&
                !Uri.TryCreate(portfolio, UriKind.Absolute, out _))
            {
                ShowErrorMessage("Некорректная ссылка на портфолио");
                PortfolioLinkTextBox.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // Восстанавливаем оригинальные значения
            FullNameTextBox.Text = _originalUser.FullName ?? "";
            EmailTextBox.Text = _originalUser.Email ?? "";
            DescriptionTextBox.Text = _originalUser.Description ?? "";
            PortfolioLinkTextBox.Text = _originalUser.PortfolioLink ?? "";

            // Выходим из режима редактирования
            DisableEditMode();

            ShowInfoMessage("Редактирование отменено");
        }

        // ===================== СООБЩЕНИЯ =====================

        private void ShowSuccessMessage(string message)
        {
            ShowMessage(message, Colors.Green);
        }

        private void ShowErrorMessage(string message)
        {
            ShowMessage(message, Colors.Red);
        }

        private void ShowInfoMessage(string message)
        {
            ShowMessage(message, Colors.DodgerBlue);
        }

        private void ShowMessage(string message, Color color)
        {
            MessageText.Text = message;
            MessagePanel.Background = new SolidColorBrush(color);
            MessagePanel.Visibility = Visibility.Visible;

            // Автоматически скрываем сообщение через 3 секунды
            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(3);
            timer.Tick += (s, e) =>
            {
                MessagePanel.Visibility = Visibility.Collapsed;
                timer.Stop();
            };
            timer.Start();
        }

        // ===================== ДРУГИЕ КНОПКИ =====================

        private void WithdrawButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                decimal balanceRub = _user.Balance / 100m;

                if (balanceRub <= 0)
                {
                    ShowErrorMessage("На балансе нет средств для вывода");
                    return;
                }

                var withdrawWindow = new WithdrawMoneyWindow(_unitOfWork, _userId);
                withdrawWindow.Owner = this;
                withdrawWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                bool? result = withdrawWindow.ShowDialog();

                // После закрытия окна проверяем, было ли успешное снятие
                if (result == true)
                {
                    // Обновляем баланс сразу в UI
                    var updatedUser = _userService.GetUserById(_userId);
                    if (updatedUser != null)
                    {
                        _user.Balance = updatedUser.Balance; // Обновляем DTO
                        decimal newBalanceRub = _user.Balance / 100m;
                        BalanceText.Text = $"{newBalanceRub:F2} ₽";
                        ShowSuccessMessage("Баланс обновлен после вывода средств");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Ошибка открытия окна вывода: {ex.Message}");
            }
        }


        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (_isEditMode)
            {
                var result = MessageBox.Show(
                    "У вас есть несохраненные изменения. Вы действительно хотите закрыть окно?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.No)
                {
                    e.Cancel = true;
                    return;
                }
            }

            base.OnClosing(e);
        }
    }
}