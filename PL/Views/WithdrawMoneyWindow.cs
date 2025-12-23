using FreelancePlatform.BLL.Services;
using FreelancePlatform.DAL;
using FreelancePlatform.DAL.Repositories;
using System;
using System.Windows;
using System.Windows.Controls;

namespace FreelancePlatform.PL.Views
{
    public partial class WithdrawMoneyWindow : Window
    {
        private readonly IFinanceService _financeService;
        private readonly int _userId;
        private decimal _currentBalance;

        public WithdrawMoneyWindow(IUnitOfWork unitOfWork, int userId)
        {
            InitializeComponent();
            _userId = userId;
            _financeService = new FinanceService(unitOfWork);

            LoadBalance();
        }

        private void LoadBalance()
        {
            try
            {
                Console.WriteLine("=== ЗАГРУЗКА БАЛАНСА ДЛЯ ВЫВОДА ===");

                // Получаем баланс в рублях
                _currentBalance = _financeService.GetUserBalance(_userId);
                Console.WriteLine($"Баланс пользователя {_userId}: {_currentBalance} руб.");

                BalanceTextBlock.Text = $"Доступно для вывода: {_currentBalance:N2} ₽";
                MaxAmountTextBlock.Text = $"Максимальная сумма: {_currentBalance:N2} ₽";

                Console.WriteLine("=== БАЛАНС ЗАГРУЖЕН ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ОШИБКА загрузки баланса: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");

                MessageBox.Show($"Ошибка загрузки баланса: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void WithdrawButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Console.WriteLine("=== ПОПЫТКА ВЫВОДА СРЕДСТВ ===");

                // Проверяем ввод суммы
                if (string.IsNullOrWhiteSpace(AmountTextBox.Text))
                {
                    MessageBox.Show("Введите сумму для вывода", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(AmountTextBox.Text, out decimal amount))
                {
                    MessageBox.Show("Введите корректную сумму (только цифры)", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Console.WriteLine($"Введенная сумма: {amount} руб.");

                // Проверяем сумму
                if (amount <= 0)
                {
                    MessageBox.Show("Сумма должна быть больше 0", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (amount < 100)
                {
                    MessageBox.Show("Минимальная сумма вывода - 100₽", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Console.WriteLine($"Баланс пользователя: {_currentBalance} руб.");
                Console.WriteLine($"Проверка: {amount} <= {_currentBalance} ?");

                if (amount > _currentBalance)
                {
                    MessageBox.Show($"Недостаточно средств для вывода.\n" +
                        $"Ваш баланс: {_currentBalance:N2}₽\n" +
                        $"Запрошено: {amount:N2}₽", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Запрос подтверждения
                var result = MessageBox.Show(
                    $"Вы действительно хотите вывести {amount:N2}₽?\n\n" +
                    $"Баланс после вывода: {(_currentBalance - amount):N2}₽",
                    "Подтверждение вывода",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                {
                    Console.WriteLine("Пользователь отменил вывод");
                    return;
                }

                Console.WriteLine("Вызов метода WithdrawMoney...");

                // Вызываем метод вывода средств
                bool success = _financeService.WithdrawMoney(_userId, amount);

                Console.WriteLine($"Результат WithdrawMoney: {success}");

                if (success)
                {
                    // Получаем актуальный баланс после вывода
                    _currentBalance = _financeService.GetUserBalance(_userId);

                    BalanceTextBlock.Text = $"Доступно для вывода: {_currentBalance:N2} ₽";
                    MaxAmountTextBlock.Text = $"Максимальная сумма: {_currentBalance:N2} ₽";

                    MessageBox.Show(
                        $"✅ Заявка на вывод {amount:N2}₽ успешно создана!\n\n" +
                        $"Новый баланс: {_currentBalance:N2}₽\n" +
                        $"Деньги будут переведены в течение 1-3 рабочих дней",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    Console.WriteLine("Вывод средств выполнен успешно");
                    DialogResult = true;
                    Close();
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"КРИТИЧЕСКАЯ ОШИБКА при выводе: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");

                MessageBox.Show(
                    $"❌ Ошибка при выводе средств:\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void MaxAmountButton_Click(object sender, RoutedEventArgs e)
        {
            AmountTextBox.Text = _currentBalance.ToString("0.00");
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Вывод средств отменен пользователем");
            DialogResult = false;
            Close();
        }

        private void QuickAmount_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null)
            {
                AmountTextBox.Text = button.Tag.ToString();
            }
        }

        private void AmountTextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            // Разрешаем только цифры и одну точку/запятую
            string newText = AmountTextBox.Text + e.Text;

            // Проверяем, что это число
            if (!decimal.TryParse(newText, out decimal result))
            {
                e.Handled = true;
                return;
            }

            // Проверяем максимальную сумму
            if (result > 1000000)
            {
                e.Handled = true;
            }
        }
    }
}