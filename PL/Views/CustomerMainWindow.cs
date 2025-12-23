using FreelancePlatform.BLL.DTO;
using FreelancePlatform.BLL.Services;
using FreelancePlatform.DAL.Entities;
using FreelancePlatform.DAL.Repositories;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FreelancePlatform.PL.Views
{
    public partial class CustomerMainWindow : Window
    {
        private readonly IUserService _userService;
        private readonly ICustomerStatisticsService _statisticsService;
        private ObservableCollection<UserDTO> _allFreelancers;
        private ObservableCollection<UserDTO> _filteredFreelancers;
        private readonly IUnitOfWork _unitOfWork;
        private readonly int _currentUserId;
        private readonly INotificationService _notificationService;

        public CustomerMainWindow(IUnitOfWork unitOfWork, int userId)
        {
            InitializeComponent();
            _unitOfWork = unitOfWork;
            _currentUserId = userId;

            _allFreelancers = new ObservableCollection<UserDTO>();
            _filteredFreelancers = new ObservableCollection<UserDTO>();
            _userService = new UserService(_unitOfWork);
            _statisticsService = new CustomerStatisticsService(_unitOfWork); // Добавлен сервис статистики
            _notificationService = new NotificationService(_unitOfWork);
            LoadFreelancers();
            LoadWalletAmount(); // Загружаем сумму кошелька
        }

        private void LoadFreelancers()
        {
            // Получаем только фрилансеров (Role = 0)
            var freelancersFromDb = _unitOfWork.Users.Find(u => u.Role == 0).ToList();

            // Заполняем количество завершенных проектов
            foreach (var f in freelancersFromDb)
            {
                f.CompletedOrdersCount = _unitOfWork.Orders
                    .Find(o => o.FreelancerId == f.Id && o.Status == 2)
                    .Count();
            }

            // Конвертируем в DTO, если используете DTO
            _allFreelancers.Clear();
            foreach (var f in freelancersFromDb)
            {
                _allFreelancers.Add(new UserDTO
                {
                    Id = f.Id,
                    FullName = f.FullName,
                    Description = f.Description,
                    Email = f.Email,
                    Rating = f.Rating,
                    CompletedOrdersCount = f.CompletedOrdersCount
                });
            }

            // Изначально все фрилансеры видны
            _filteredFreelancers.Clear();
            foreach (var f in _allFreelancers)
            {
                _filteredFreelancers.Add(f);
            }

            // Устанавливаем ItemsSource
            FreelancersItemsControl.ItemsSource = _filteredFreelancers;

            // Обновляем счетчик
            UpdateFreelancersCount();
        }


        private void LoadWalletAmount()
        {
            try
            {
                // Используем FinanceService для получения баланса
                var financeService = new FinanceService(_unitOfWork);
                decimal balance = financeService.GetUserBalance(_currentUserId);

                WalletAmountText.Text = $"{balance:N0} ₽";
                Console.WriteLine($"Баланс загружен через FinanceService: {balance:N0} ₽");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки кошелька: {ex.Message}");
                WalletAmountText.Text = "Ошибка";
            }
        }

        private void ApplyFilters()
        {
            // Проверяем что коллекции не null
            if (_allFreelancers == null || _filteredFreelancers == null)
                return;

            // Очищаем отфильтрованную коллекцию
            _filteredFreelancers.Clear();

            // Если нет данных, просто обновляем счетчик
            if (_allFreelancers.Count == 0)
            {
                UpdateFreelancersCount();
                return;
            }

            var filtered = _allFreelancers.AsEnumerable();

            // Фильтр по поисковому тексту
            string searchText = SearchTextBox.Text;
            if (!string.IsNullOrWhiteSpace(searchText) && searchText != "Поиск по имени, фамилии или навыкам")
            {
                string searchLower = searchText.ToLower();
                filtered = filtered.Where(f =>
                    (f.FullName != null && f.FullName.ToLower().Contains(searchLower)) ||
                    (f.Description != null && f.Description.ToLower().Contains(searchLower)) ||
                    (f.Email != null && f.Email.ToLower().Contains(searchLower)));
            }

            // Фильтр по направлению
            if (DirectionComboBox.SelectedItem is ComboBoxItem directionItem &&
                directionItem.Content.ToString() != "Все направления")
            {
                string direction = directionItem.Content.ToString().ToLower();
                filtered = filtered.Where(f =>
                    f.Description != null && f.Description.ToLower().Contains(direction));
            }

            // Фильтр по рейтингу
            if (RatingComboBox.SelectedItem is ComboBoxItem ratingItem &&
                ratingItem.Content.ToString() != "Любой рейтинг")
            {
                string rating = ratingItem.Content.ToString();
                if (rating == "5 звезд")
                    filtered = filtered.Where(f => f.Rating >= 5);
                else if (rating == "4+ звезды")
                    filtered = filtered.Where(f => f.Rating >= 4);
                else if (rating == "3+ звезды")
                    filtered = filtered.Where(f => f.Rating >= 3);
            }

            // Фильтр по опыту
            if (ExperienceComboBox.SelectedItem is ComboBoxItem experienceItem &&
                experienceItem.Content.ToString() != "Любой опыт")
            {
                string experience = experienceItem.Content.ToString();
                if (experience == "5+ лет")
                    filtered = filtered.Where(f => f.CompletedOrdersCount >= 20);
                else if (experience == "3-5 лет")
                    filtered = filtered.Where(f => f.CompletedOrdersCount >= 10 && f.CompletedOrdersCount < 20);
                else if (experience == "1-3 года")
                    filtered = filtered.Where(f => f.CompletedOrdersCount >= 5 && f.CompletedOrdersCount < 10);
                else if (experience == "До 1 года")
                    filtered = filtered.Where(f => f.CompletedOrdersCount < 5);
            }

            // Добавляем отфильтрованные данные в коллекцию
            foreach (var freelancer in filtered)
            {
                _filteredFreelancers.Add(freelancer);
            }

            UpdateFreelancersCount();
        }

        private void UpdateFreelancersCount()
        {
            if (FreelancersCountText != null && _filteredFreelancers != null)
            {
                FreelancersCountText.Text = $"Найдено: {_filteredFreelancers.Count} фрилансеров";
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox.Text == "Поиск по имени, фамилии или навыкам")
            {
                SearchTextBox.Text = "";
                SearchTextBox.Foreground = Brushes.Black;
            }
        }

        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                SearchTextBox.Text = "Поиск по имени, фамилии или навыкам";
                SearchTextBox.Foreground = Brushes.Gray;
            }
        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            // Сбрасываем все фильтры
            DirectionComboBox.SelectedIndex = 0;
            RatingComboBox.SelectedIndex = 0;
            ExperienceComboBox.SelectedIndex = 0;
            PriceComboBox.SelectedIndex = 0;

            // Очищаем поиск
            SearchTextBox.Text = "Поиск по имени, фамилии или навыкам";
            SearchTextBox.Foreground = Brushes.Gray;

            // Возвращаем все записи
            if (_allFreelancers != null && _filteredFreelancers != null)
            {
                _filteredFreelancers.Clear();
                foreach (var freelancer in _allFreelancers)
                {
                    _filteredFreelancers.Add(freelancer);
                }
                UpdateFreelancersCount();
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        // ====== НОВЫЙ МЕТОД: КНОПКА "МОЯ СТАТИСТИКА" ======
        private void MyStatisticsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var statisticsWindow = new CustomerStatisticsWindow(_currentUserId, _statisticsService);
                statisticsWindow.Owner = this;
                statisticsWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                statisticsWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии статистики: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ====== НОВЫЙ МЕТОД: КНОПКА "ЭКСПОРТ ОТЧЕТА" ======
        private void ExportReportButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveDialog = new Microsoft.Win32.SaveFileDialog
                {
                    FileName = $"Отчет_заказчика_{DateTime.Now:yyyyMMdd_HHmm}",
                    Filter = "PDF файлы (*.pdf)|*.pdf|Excel файлы (*.xlsx)|*.xlsx"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    ReportFormat format = saveDialog.FilterIndex switch
                    {
                        1 => ReportFormat.PDF,
                        2 => ReportFormat.Excel,
                        _ => ReportFormat.PDF
                    };

                    var reportBytes = _statisticsService.GenerateStatisticsReport(_currentUserId, format);
                    System.IO.File.WriteAllBytes(saveDialog.FileName, reportBytes);

                    MessageBox.Show("Отчет успешно экспортирован!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void HireButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null)
            {
                if (int.TryParse(button.Tag.ToString(), out int freelancerId))
                {
                    try
                    {
                        // 1. Открываем окно профиля фрилансера
                        var publicWindow = new FreelancerPublicWindow();
                        publicWindow.LoadFreelancer(freelancerId, _unitOfWork);
                        publicWindow.Owner = this;
                        publicWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                        publicWindow.ShowDialog();

                        // 2. Спрашиваем, хочет ли заказчик нанять этого фрилансера
                        var result = MessageBox.Show(
                            "Хотите нанять этого фрилансера на ваши заказы?",
                            "Нанять фрилансера",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            // 3. Открываем окно выбора заказов
                            var selectOrderWindow = new SelectOrderForHireWindow(
                                _unitOfWork, _currentUserId, freelancerId);
                            selectOrderWindow.Owner = this;

                            if (selectOrderWindow.ShowDialog() == true)
                            {
                                var selectedOrderIds = selectOrderWindow.SelectedOrderIds;
                                var customer = _unitOfWork.Users.Get(_currentUserId);
                                var freelancer = _unitOfWork.Users.Get(freelancerId);

                                if (customer == null || freelancer == null)
                                {
                                    MessageBox.Show("Ошибка: не удалось получить данные пользователей",
                                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                    return;
                                }

                                Console.WriteLine($"Нанимаем фрилансера {freelancer.FullName} на {selectedOrderIds.Count} заказов");

                                // 4. Для каждого выбранного заказа
                                foreach (var orderId in selectedOrderIds)
                                {
                                    var order = _unitOfWork.Orders.Get(orderId);
                                    if (order == null) continue;

                                    Console.WriteLine($"Обрабатываем заказ ID: {orderId}, Title: {order.Title}");

                                    // 4.1 Создаем запись о приглашении в заявках
                                    try
                                    {
                                        CreateHireInvitation(orderId, freelancerId);
                                        Console.WriteLine($"Приглашение создано для заказа {orderId}");
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"Ошибка создания приглашения: {ex.Message}");
                                    }

                                    // 4.2 Отправляем уведомление фрилансеру ЧЕРЕЗ НОВЫЙ МЕТОД
                                    SendHireNotificationToFreelancer(orderId, freelancerId, customer.FullName);
                                }

                                MessageBox.Show(
                                    $"Приглашение отправлено фрилансеру {freelancer.FullName}\n" +
                                    $"Заказов: {selectedOrderIds.Count}\n\n" +
                                    $"Фрилансер получил уведомление и может принять или отклонить ваше предложение.",
                                    "Успех",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при найме: {ex.Message}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }


        private void CreateHireInvitation(int orderId, int freelancerId)
        {
            try
            {
                var applicationService = new ApplicationService(_unitOfWork);
                var order = _unitOfWork.Orders.Get(orderId);
                var customer = _unitOfWork.Users.Get(_currentUserId);

                if (order == null || customer == null)
                {
                    Console.WriteLine($"Ошибка: Заказ {orderId} или заказчик {_currentUserId} не найдены");
                    return;
                }

                // Создаем приглашение с сообщением
                string message = $"Приглашение на работу от {customer.FullName}\n" +
                                $"Заказ: {order.Title}\n" +
                                $"Бюджет: {(order.Budget / 100m):N0} ₽";

                applicationService.CreateHireInvitation(orderId, freelancerId, _currentUserId, message);
                Console.WriteLine($"Приглашение создано: заказ {orderId}, фрилансер {freelancerId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка создания приглашения: {ex.Message}");
                // Не прерываем весь процесс из-за ошибки в одном приглашении
            }
        }


        private void MyOrdersButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var orderService = new OrderService(_unitOfWork);
                var ordersWindow = new CustomerOrdersWindow(orderService, _currentUserId);

                ordersWindow.Owner = this;
                ordersWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                ordersWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии заказов: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void SendHireNotificationToFreelancer(int orderId, int freelancerId, string customerName)
        {
            try
            {
                var order = _unitOfWork.Orders.Get(orderId);
                if (order == null)
                {
                    Console.WriteLine($"Заказ с ID {orderId} не найден");
                    return;
                }

                var freelancer = _unitOfWork.Users.Get(freelancerId);
                if (freelancer == null)
                {
                    Console.WriteLine($"Фрилансер с ID {freelancerId} не найден");
                    return;
                }

                Console.WriteLine($"Создаем уведомление для фрилансера {freelancer.FullName} о заказе {order.Title}");

                // ВАЖНО: Добавляем ID заказа в начало сообщения в понятном формате
                var notification = new Notification
                {
                    UserId = freelancerId,
                    Message = $"ID заказа: {order.Id}\n\n" +  // ПЕРВОЙ СТРОКОЙ ID заказа для парсинга!
                              $"НОВОЕ ПРЕДЛОЖЕНИЕ РАБОТЫ\n\n" +
                              $"Заказчик: {customerName}\n" +
                              $"Заказ: {order.Title}\n" +
                              $"Бюджет: {(order.Budget / 100m):N0} ₽\n" +
                              $"Срок: {order.Deadline?.ToString("dd.MM.yyyy") ?? "Не указан"}\n" +
                              $"Категория: {order.Category}\n\n" +
                              $"Перейдите в раздел 'Уведомления' чтобы принять или отклонить предложение.",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                };

                _unitOfWork.Notifications.Add(notification);
                _unitOfWork.Save();

                Console.WriteLine($"Уведомление создано для фрилансера {freelancerId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка создания уведомления: {ex.Message}");
                MessageBox.Show($"Ошибка отправки уведомления: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MyProfileButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var profileWindow = new FreelancerProfileWindow(_unitOfWork, _currentUserId);
                profileWindow.Owner = this;
                profileWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                profileWindow.ShowDialog();

                // После закрытия окна профиля обновляем данные
                LoadWalletAmount(); // Обновляем баланс
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии профиля: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

      
        private void PayOrderButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var financeService = new FinanceService(_unitOfWork);
                var payWindow = new PayOrderWindow(financeService, _unitOfWork, _currentUserId); // Создание НОВОГО окна

                payWindow.Owner = this;
                payWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;

                var result = payWindow.ShowDialog(); // Открытие

                if (result == true)
                {
                    LoadWalletAmount(); // Обновляем баланс
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия окна оплаты: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

      
        private void TopUpWalletButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var financeService = new FinanceService(_unitOfWork);
                var topUpWindow = new TopUpWalletWindow(financeService, _currentUserId);

                topUpWindow.Owner = this;
                topUpWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;

                var result = topUpWindow.ShowDialog();

                if (result == true)
                {
                    
                    LoadWalletAmount(); // Обновляем баланс
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия окна пополнения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

      
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadFreelancers(); // Обновляем список фрилансеров
            LoadWalletAmount(); // Обновляем баланс

            MessageBox.Show("Данные обновлены!", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}