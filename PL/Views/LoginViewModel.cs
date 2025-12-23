using FreelancePlatform.BLL.Services;
using FreelancePlatform.Helpers;
using FreelancePlatform.DAL.Repositories;
using System.Windows;

namespace FreelancePlatform.PL.View;

public class LoginViewModel : ViewModelBase
{
    private readonly AuthService _auth = new AuthService(new MockUserRepository());

    public string Login { get; set; } = "";

    public RelayCommand LoginCommand => new RelayCommand(param =>
    {
        var passBox = param as System.Windows.Controls.PasswordBox;
        if (passBox == null) return;

        var result = _auth.Login(Login, passBox.Password);

        if (result == null)
        {
            MessageBox.Show("Неверный логин или пароль");
            return;
        }

        MessageBox.Show($"Вход успешно: {result.Role}");
    });
}
