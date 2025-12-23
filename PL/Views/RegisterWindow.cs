using System;
using System.Windows;
using System.Windows.Controls;
using FreelancePlatform.BLL.DTO;
using FreelancePlatform.BLL.Services;
using FreelancePlatform.DAL.Repositories;

namespace FreelancePlatform.PL.Views
{
    public partial class RegisterWindow : Window
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserService _userService;

        public RegisterWindow(IUnitOfWork unitOfWork)
        {
            InitializeComponent();
            _unitOfWork = unitOfWork;
            _userService = new UserService(_unitOfWork);

            // Очищаем сообщения валидации
            ClearValidationMessages();

            // Устанавливаем фокус
            UsernameTextBox.Focus();
        }

        private void ClearValidationMessages()
        {
            PasswordValidationText.Text = "";
            ConfirmPasswordValidationText.Text = "";
            EmailValidationText.Text = "";
            StatusText.Text = "";
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClearValidationMessages();

                if (!ValidateFields())
                    return;

                // Создание DTO пользователя
                var userDto = new UserDTO
                {
                    Username = UsernameTextBox.Text.Trim(),
                    Password = PasswordBox.Password,
                    FullName = FullNameTextBox.Text.Trim(),
                    Email = EmailTextBox.Text.Trim(),
                   
                    Role = (FreelancerRadioButton.IsChecked == true ? 0 : 1).ToString(), // int -> string
                    Rating = 0,
                    RegistrationDate = DateTime.Now,
                    LastActivity = DateTime.Now,
                    ResponsesCount = 0,
                    CompletedOrdersCount = 0
                };

                // ... остальной код ...
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Ошибка регистрации: {ex.Message}";
                StatusText.Foreground = System.Windows.Media.Brushes.Red;
            }
        }

        private bool ValidateFields()
        {
            bool isValid = true;

            // Валидация логина
            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                StatusText.Text = "Введите имя пользователя";
                StatusText.Foreground = System.Windows.Media.Brushes.Red;
                isValid = false;
            }
            else if (UsernameTextBox.Text.Length < 3)
            {
                StatusText.Text = "Имя пользователя должно содержать минимум 3 символа";
                StatusText.Foreground = System.Windows.Media.Brushes.Red;
                isValid = false;
            }

            // Валидация пароля
            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                PasswordValidationText.Text = "Введите пароль";
                isValid = false;
            }
            else if (PasswordBox.Password.Length < 6)
            {
                PasswordValidationText.Text = "Пароль должен содержать минимум 6 символов";
                isValid = false;
            }

            // Валидация подтверждения пароля
            if (string.IsNullOrWhiteSpace(ConfirmPasswordBox.Password))
            {
                ConfirmPasswordValidationText.Text = "Подтвердите пароль";
                isValid = false;
            }
            else if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                ConfirmPasswordValidationText.Text = "Пароли не совпадают";
                isValid = false;
            }

            // Валидация email
            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                EmailValidationText.Text = "Введите email";
                isValid = false;
            }
            else if (!IsValidEmail(EmailTextBox.Text))
            {
                EmailValidationText.Text = "Введите корректный email адрес";
                isValid = false;
            }

            return isValid;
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
            this.Close();
        }

        // Обработчики для очистки сообщений об ошибках при вводе
        private void UsernameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            StatusText.Text = "";
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordValidationText.Text = "";
            StatusText.Text = "";
        }

        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            ConfirmPasswordValidationText.Text = "";
            StatusText.Text = "";
        }

        private void EmailTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            EmailValidationText.Text = "";
            StatusText.Text = "";
        }

        // Горячие клавиши
        private void TextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                e.Handled = true;

                // Переход к следующему полю
                if (sender == UsernameTextBox)
                    PasswordBox.Focus();
                else if (sender == PasswordBox)
                    ConfirmPasswordBox.Focus();
                else if (sender == ConfirmPasswordBox)
                    FullNameTextBox.Focus();
                else if (sender == FullNameTextBox)
                    EmailTextBox.Focus();
               
            }
        }

        private void PasswordBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            TextBox_KeyDown(sender, e);
        }
    }
}