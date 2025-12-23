using FreelancePlatform.BLL.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace FreelancePlatform.PL.Views
{
    public partial class TopUpWalletWindow : Window
    {
        private readonly IFinanceService _financeService;
        private readonly int _customerId;
        private bool _isProcessing = false;

        public TopUpWalletWindow(IFinanceService financeService, int customerId)
        {
            InitializeComponent();
            _financeService = financeService;
            _customerId = customerId;
            Title = $"Пополнение кошелька (ID: {customerId})";

            LoadCurrentBalance();
        }

        private void LoadCurrentBalance()
        {
            try
            {
                if (!IsWindowValid()) return;

                decimal balance = _financeService.GetUserBalance(_customerId);
                Dispatcher.Invoke(() =>
                {
                    if (CurrentBalanceText != null)
                        CurrentBalanceText.Text = $"Текущий баланс: {balance:N0} ₽";
                });
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                {
                    if (CurrentBalanceText != null)
                        CurrentBalanceText.Text = "Текущий баланс: Ошибка загрузки";
                });
                Console.WriteLine($"Ошибка загрузки баланса: {ex.Message}");
            }
        }

        private void TopUpButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isProcessing) return;
            _isProcessing = true;

            try
            {
                if (!IsWindowValid())
                {
                    _isProcessing = false;
                    return;
                }

                decimal amount = GetSelectedAmount();

                if (amount <= 0)
                {
                    ShowMessageIfWindowValid("Введите корректную сумму для пополнения", "Ошибка", MessageBoxImage.Warning);
                    _isProcessing = false;
                    return;
                }

                if (amount > 100000)
                {
                    ShowMessageIfWindowValid("Сумма пополнения не может превышать 100 000 ₽", "Ошибка", MessageBoxImage.Warning);
                    _isProcessing = false;
                    return;
                }

                bool success = _financeService.TopUpWallet(_customerId, amount);

                if (success)
                {
                    decimal newBalance = _financeService.GetUserBalance(_customerId);

                    ShowMessageIfWindowValid(
                        $"Кошелек успешно пополнен на {amount:N0} ₽!\n" +
                        $"Новый баланс: {newBalance:N0} ₽",
                        "Успех",
                        MessageBoxImage.Information);

                    SafeCloseWithResult(true);
                }
                else
                {
                    ShowMessageIfWindowValid("Ошибка при пополнении кошелька", "Ошибка", MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                ShowMessageIfWindowValid($"Ошибка при пополнении: {ex.Message}", "Ошибка", MessageBoxImage.Error);
            }
            finally
            {
                _isProcessing = false;
            }
        }

        private decimal GetSelectedAmount()
        {
            try
            {
                if (!IsWindowValid()) return 0;

                decimal result = 0;

                Dispatcher.Invoke(() =>
                {
                    // Проверяем выбранную радио-кнопку
                    if (AmountPanel != null)
                    {
                        var selectedRadio = AmountPanel.Children
                            .OfType<RadioButton>()
                            .FirstOrDefault(r => r.IsChecked == true);

                        if (selectedRadio != null)
                        {
                            string amountText = selectedRadio.Content.ToString()
                                .Replace("₽", "")
                                .Replace(" ", "")
                                .Trim();

                            if (decimal.TryParse(amountText, out decimal radioAmount))
                            {
                                result = radioAmount;
                                return;
                            }
                        }
                    }

                    // Пробуем получить сумму из текстового поля
                    if (CustomAmountTextBox != null &&
                        decimal.TryParse(CustomAmountTextBox.Text, out decimal customAmount))
                    {
                        result = customAmount;
                    }
                });

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetSelectedAmount: {ex.Message}");
                return 0;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            SafeCloseWithResult(false);
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!IsWindowValid()) return;

                Dispatcher.Invoke(() =>
                {
                    if (sender is RadioButton radioButton && CustomAmountTextBox != null)
                    {
                        string amountText = radioButton.Content.ToString()
                            .Replace("₽", "")
                            .Replace(" ", "")
                            .Trim();

                        CustomAmountTextBox.Text = amountText;
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в RadioButton_Checked: {ex.Message}");
            }
        }

        private void CustomAmountTextBox_PreviewTextInput(object sender,
            System.Windows.Input.TextCompositionEventArgs e)
        {
            try
            {
                // Разрешаем только цифры
                foreach (char c in e.Text)
                {
                    if (!char.IsDigit(c))
                    {
                        e.Handled = true;
                        return;
                    }
                }

                // Проверяем общую строку
                string newText = CustomAmountTextBox.Text + e.Text;
                if (!string.IsNullOrEmpty(newText))
                {
                    if (!decimal.TryParse(newText, out decimal amount) || amount > 100000)
                    {
                        e.Handled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в PreviewTextInput: {ex.Message}");
            }
        }

        private void CustomAmountTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (!IsWindowValid()) return;

                Dispatcher.Invoke(() =>
                {
                    if (AmountPanel == null) return;

                    // Снимаем выделение с радио-кнопок при вводе суммы вручную
                    foreach (var child in AmountPanel.Children)
                    {
                        if (child is RadioButton radioButton)
                        {
                            radioButton.IsChecked = false;
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в TextChanged: {ex.Message}");
            }
        }

        #region Вспомогательные методы для безопасной работы с окном

        private bool IsWindowValid()
        {
            return this != null &&
                   this.IsLoaded &&
                   this.IsVisible;
        }

        private void ShowMessageIfWindowValid(string message, string title = "Информация",
            MessageBoxImage icon = MessageBoxImage.Information)
        {
            if (IsWindowValid())
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show(this, message, title, MessageBoxButton.OK, icon);
                });
            }
        }

        private void SafeClose()
        {
            if (IsWindowValid())
            {
                Dispatcher.Invoke(() =>
                {
                    try
                    {
                        Close();
                    }
                    catch (InvalidOperationException)
                    {
                        // Окно уже закрыто - игнорируем
                    }
                });
            }
        }

        private void SafeCloseWithResult(bool? dialogResult)
        {
            if (IsWindowValid())
            {
                Dispatcher.Invoke(() =>
                {
                    try
                    {
                        DialogResult = dialogResult;
                        Close();
                    }
                    catch (InvalidOperationException)
                    {
                        // Окно уже закрыто - игнорируем
                    }
                });
            }
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // Отписываемся от событий
            // Обратите внимание: в XAML кнопки имеют обработчики, подписанные через Click="..."
            // Не нужно отписываться вручную, WPF делает это автоматически при закрытии окна
            base.OnClosing(e);
        }

        #endregion
    }
}