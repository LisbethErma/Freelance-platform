using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using FreelancePlatform.BLL.DTO;
using FreelancePlatform.BLL.Services;
using FreelancePlatform.BLL.ViewModels;

namespace FreelancePlatform.PL.ViewModels
{
    public class FreelancerOrdersViewModel : ObservableObject
    {
        private readonly IOrderService _orderService;
        private readonly int _currentUserId;

        private ObservableCollection<OrderDTO> _allOrders;
        private ObservableCollection<OrderDTO> _filteredOrders;
        private ObservableCollection<string> _categories;
        private string _searchText;
        private string _selectedCategory;
        private string _minBudgetText;
        private string _maxBudgetText;
        private int _ordersCount;

        public ObservableCollection<OrderDTO> FilteredOrders
        {
            get => _filteredOrders;
            set => SetProperty(ref _filteredOrders, value);
        }

        public ObservableCollection<string> Categories
        {
            get => _categories;
            set => SetProperty(ref _categories, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                SetProperty(ref _searchText, value);
                ApplyFilters();
            }
        }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                SetProperty(ref _selectedCategory, value);
                ApplyFilters();
            }
        }

        public string MinBudgetText
        {
            get => _minBudgetText;
            set
            {
                SetProperty(ref _minBudgetText, value);
                ApplyFilters();
            }
        }

        public string MaxBudgetText
        {
            get => _maxBudgetText;
            set
            {
                SetProperty(ref _maxBudgetText, value);
                ApplyFilters();
            }
        }

        public int OrdersCount
        {
            get => _ordersCount;
            set => SetProperty(ref _ordersCount, value);
        }

        public ICommand LoadOrdersCommand { get; }
        public ICommand ApplyToOrderCommand { get; }

        public FreelancerOrdersViewModel(IOrderService orderService, int userId)
        {
            _orderService = orderService;
            _currentUserId = userId;

            _allOrders = new ObservableCollection<OrderDTO>();
            _filteredOrders = new ObservableCollection<OrderDTO>();
            _categories = new ObservableCollection<string>();

            LoadOrdersCommand = new RelayCommand(LoadOrders);
            ApplyToOrderCommand = new RelayCommand(ApplyToOrder);

            SelectedCategory = "Все категории";

            // ИНИЦИАЛИЗАЦИЯ ПРИ СОЗДАНИИ ViewModel
            // Если нужно загрузить сразу при создании
            // LoadCategoriesFromService();
        }

        private void LoadOrders(object parameter = null)
        {
            try
            {
                var orders = _orderService.GetOpenOrders();

                // Загружаем заказы
                _allOrders.Clear();
                foreach (var order in orders)
                {
                    _allOrders.Add(order);
                }

                // ОПЦИЯ 1: Загружаем категории из заказов (локально)
                LoadCategoriesFromLocalOrders();

                // ОПЦИЯ 2: ИЛИ загружаем категории из БД (через сервис)
                // LoadCategoriesFromService();

                // Применяем фильтры
                ApplyFilters();

                System.Diagnostics.Debug.WriteLine($"Загружено заказов: {_allOrders.Count}, Категорий: {_categories.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки заказов: {ex.Message}");
                System.Windows.MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}",
                    "Ошибка", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        // Метод 1: Загружает категории из локально загруженных заказов
        private void LoadCategoriesFromLocalOrders()
        {
            try
            {
                Categories.Clear();
                Categories.Add("Все категории");

                // Получаем уникальные категории из загруженных заказов
                var uniqueCategories = _allOrders
                    .Where(o => !string.IsNullOrWhiteSpace(o.Category))
                    .Select(o => o.Category.Trim())
                    .Distinct()
                    .OrderBy(c => c);

                foreach (var category in uniqueCategories)
                {
                    Categories.Add(category);
                }

                System.Diagnostics.Debug.WriteLine($"Загружено {uniqueCategories.Count()} категорий из заказов");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки категорий из заказов: {ex.Message}");
                // Оставляем только "Все категории" в случае ошибки
            }
        }

        // Метод 2: Загружает категории напрямую из БД через сервис
        private void LoadCategoriesFromService()
        {
            try
            {
                Categories.Clear();
                Categories.Add("Все категории");

                // Используем новый метод сервиса
                var categoriesFromDb = _orderService.GetOrderCategories();

                foreach (var category in categoriesFromDb)
                {
                    Categories.Add(category);
                }

                System.Diagnostics.Debug.WriteLine($"Загружено {categoriesFromDb.Count()} категорий из БД");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки категорий из БД: {ex.Message}");

                // Fallback: загружаем из локальных заказов
                LoadCategoriesFromLocalOrders();
            }
        }

        private void ApplyFilters()
        {
            if (_allOrders == null || _allOrders.Count == 0)
            {
                FilteredOrders.Clear();
                OrdersCount = 0;
                return;
            }

            var filtered = _allOrders.AsEnumerable();

            // Фильтр по поисковому тексту
            if (!string.IsNullOrWhiteSpace(SearchText) &&
                SearchText != "Поиск по названию или описанию")
            {
                string searchLower = SearchText.ToLower();
                filtered = filtered.Where(o =>
                    (o.Title?.ToLower().Contains(searchLower) ?? false) ||
                    (o.Description?.ToLower().Contains(searchLower) ?? false));
            }

            // Фильтр по категории
            if (!string.IsNullOrWhiteSpace(SelectedCategory) && SelectedCategory != "Все категории")
            {
                filtered = filtered.Where(o => o.Category == SelectedCategory);
            }

            // Фильтр по минимальному бюджету
            if (!string.IsNullOrWhiteSpace(MinBudgetText) && decimal.TryParse(MinBudgetText, out decimal minBudget))
            {
                filtered = filtered.Where(o => o.Budget >= minBudget);
            }

            // Фильтр по максимальному бюджету
            if (!string.IsNullOrWhiteSpace(MaxBudgetText) && decimal.TryParse(MaxBudgetText, out decimal maxBudget))
            {
                filtered = filtered.Where(o => o.Budget <= maxBudget);
            }

            FilteredOrders = new ObservableCollection<OrderDTO>(filtered);
            OrdersCount = FilteredOrders.Count;
        }

        private void ApplyToOrder(object parameter)
        {
            if (parameter is int orderId)
            {
                try
                {
                    bool success = _orderService.AssignFreelancer(orderId, _currentUserId);
                    if (success)
                    {
                        System.Windows.MessageBox.Show("Вы успешно откликнулись на заказ!",
                            "Успех", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);

                        // Обновляем список заказов
                        LoadOrders();
                    }
                    else
                    {
                        System.Windows.MessageBox.Show("Не удалось откликнуться на заказ. Возможно, заказ уже занят.",
                            "Ошибка", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Ошибка при отклике на заказ: {ex.Message}",
                        "Ошибка", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }

        public void ResetFilters()
        {
            SearchText = "";
            SelectedCategory = "Все категории";
            MinBudgetText = "";
            MaxBudgetText = "";
            ApplyFilters();
        }
    }
}