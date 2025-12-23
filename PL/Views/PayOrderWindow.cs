using FreelancePlatform.BLL.Services;
using FreelancePlatform.DAL.Repositories;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace FreelancePlatform.PL.Views
{
    public partial class PayOrderWindow : Window
    {
        private readonly IFinanceService _financeService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly int _customerId;
        private bool _isProcessing = false;

        public PayOrderWindow(IFinanceService financeService, IUnitOfWork unitOfWork, int customerId)
        {
            InitializeComponent();
            _financeService = financeService;
            _unitOfWork = unitOfWork;
            _customerId = customerId;
            Title = $"Оплата заказа (Клиент ID: {customerId})";

            LoadOrders();
            LoadCustomerBalance();
        }

        private void LoadOrders()
        {
            try
            {
                // Получаем заказы текущего пользователя, которые В РАБОТЕ (не завершены)
                var orders = _unitOfWork.Orders.GetAll()
                    .Where(o => o.CustomerId == _customerId &&
                               o.Status == 1 && // Только "В работе" (1), не Completed (2)
                               o.FreelancerId.HasValue)
                    .ToList();

                // ДЕБАГ: выводим информацию о заказах
                Console.WriteLine($"Найдено заказов для оплаты: {orders.Count}");

                OrdersComboBox.ItemsSource = orders;
                OrdersComboBox.DisplayMemberPath = "Title";
                OrdersComboBox.SelectedValuePath = "Id";

                if (orders.Any())
                {
                    OrdersComboBox.SelectedIndex = 0;
                }
                else
                {
                    // Если нет заказов для оплаты, просто показываем сообщение
                    // но НЕ закрываем окно автоматически
                    MessageBox.Show("У вас нет заказов для оплаты.\n\nЗаказы должны быть:\n1. В статусе 'В работе'\n2. С назначенным фрилансером\n3. Еще не оплаченные",
                        "Информация",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    // Делаем кнопку оплаты неактивной
                    PayButton.IsEnabled = false;
                    OrderInfoTextBlock.Text = "Нет доступных заказов для оплаты.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}\n\nДетали: {ex.InnerException?.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Console.WriteLine($"Полная ошибка LoadOrders: {ex}");
            }
        }

        private void LoadCustomerBalance()
        {
            try
            {
                decimal balance = _financeService.GetUserBalance(_customerId);
                CustomerBalanceText.Text = $"Ваш баланс: {balance:N0} ₽";
                Console.WriteLine($"Баланс загружен: {balance:N0} ₽ для пользователя {_customerId}");
            }
            catch (Exception ex)
            {
                CustomerBalanceText.Text = "Ошибка загрузки баланса";
                Console.WriteLine($"Ошибка загрузки баланса: {ex.Message}");
            }
        }

        private void PayButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isProcessing) return;
            _isProcessing = true;

            try
            {
                if (OrdersComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите заказ для оплаты", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    _isProcessing = false;
                    return;
                }

                var selectedOrder = (DAL.Entities.Order)OrdersComboBox.SelectedItem;

                if (!selectedOrder.FreelancerId.HasValue)
                {
                    MessageBox.Show("Для этого заказа не назначен фрилансер", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    _isProcessing = false;
                    return;
                }

                // Используем BudgetDecimal, который преобразует из копеек в рубли
                decimal amount = selectedOrder.Budget / 100m;

                // Получаем текущий баланс
                decimal customerBalance = _financeService.GetUserBalance(_customerId);

                Console.WriteLine($"Попытка оплаты: сумма {amount:N0} ₽, баланс {customerBalance:N0} ₽");

                if (customerBalance < amount)
                {
                    MessageBox.Show($"Недостаточно средств. Требуется: {amount:N0} ₽, доступно: {customerBalance:N0} ₽",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    _isProcessing = false;
                    return;
                }

                // Запрашиваем подтверждение
                var freelancer = _unitOfWork.Users.Get(selectedOrder.FreelancerId.Value);
                string freelancerName = freelancer?.FullName ?? $"ID: {selectedOrder.FreelancerId}";

                var result = MessageBox.Show(
                    $"Вы действительно хотите оплатить заказ?\n\n" +
                    $"Название: {selectedOrder.Title}\n" +
                    $"Фрилансер: {freelancerName}\n" +
                    $"Сумма к оплате: {amount:N0} ₽\n\n" +
                    $"После оплаты деньги будут переведены фрилансеру.",
                    "Подтверждение оплаты",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                {
                    _isProcessing = false;
                    return;
                }

                // Выполняем оплату через FinanceService
                bool success = _financeService.PayForOrder(
                    selectedOrder.Id,
                    _customerId,
                    selectedOrder.FreelancerId.Value,
                    amount
                );

                if (success)
                {
                    // Получаем обновленный баланс
                    decimal newBalance = _financeService.GetUserBalance(_customerId);

                    MessageBox.Show($"Заказ успешно оплачен!\n\n" +
                        $"Переведено фрилансеру: {amount:N0} ₽\n" +
                        $"Ваш новый баланс: {newBalance:N0} ₽",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при оплате заказа. Проверьте баланс и повторите попытку.",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оплате: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Console.WriteLine($"Полная ошибка PayButton_Click: {ex}");
            }
            finally
            {
                _isProcessing = false;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void OrdersComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (OrdersComboBox.SelectedItem is DAL.Entities.Order selectedOrder)
            {
                var freelancer = _unitOfWork.Users.Get(selectedOrder.FreelancerId ?? 0);
                string freelancerName = freelancer?.FullName ?? $"ID: {selectedOrder.FreelancerId}";

                // Преобразуем статус в читаемый текст
                string statusText = selectedOrder.Status switch
                {
                    0 => "Открыт",
                    1 => "В работе",
                    2 => "Завершен",
                    3 => "Отменен",
                    4 => "Оплачен",
                    _ => $"Статус: {selectedOrder.Status}"
                };

                // Конвертируем бюджет из копеек в рубли
                decimal amountInRubles = selectedOrder.Budget / 100m;

                OrderInfoTextBlock.Text =
                    $"Название: {selectedOrder.Title}\n" +
                    $"Описание: {selectedOrder.Description}\n" +
                    $"Фрилансер: {freelancerName}\n" +
                    $"Статус: {statusText}\n" +
                    $"Сумма: {amountInRubles:N0} ₽\n" +
                    $"Срок: {selectedOrder.Deadline:dd.MM.yyyy}";
            }
        }
    }
}