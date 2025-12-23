using FreelancePlatform.BLL.DTO;
using FreelancePlatform.BLL.Services;
using FreelancePlatform.BLL.ViewModels;
using System.Collections.ObjectModel;
using System.Linq;

namespace FreelancePlatform.PL.ViewModels
{
    public class FreelancerViewModel : ObservableObject
    {
        private readonly IUserService _userService;

        private ObservableCollection<UserDTO> _allFreelancers;
        private ObservableCollection<UserDTO> _filteredFreelancers;
        private string _searchText;
        private string _selectedDirection;
        private string _selectedRating;
        private string _selectedExperience;
        private string _selectedPrice;
        private int _freelancersCount;

        public ObservableCollection<UserDTO> FilteredFreelancers
        {
            get => _filteredFreelancers;
            set => SetProperty(ref _filteredFreelancers, value);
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

        public string SelectedDirection
        {
            get => _selectedDirection;
            set
            {
                SetProperty(ref _selectedDirection, value);
                ApplyFilters();
            }
        }

        public string SelectedRating
        {
            get => _selectedRating;
            set
            {
                SetProperty(ref _selectedRating, value);
                ApplyFilters();
            }
        }

        public string SelectedExperience
        {
            get => _selectedExperience;
            set
            {
                SetProperty(ref _selectedExperience, value);
                ApplyFilters();
            }
        }

        public string SelectedPrice
        {
            get => _selectedPrice;
            set
            {
                SetProperty(ref _selectedPrice, value);
                ApplyFilters();
            }
        }

        public int FreelancersCount
        {
            get => _freelancersCount;
            set => SetProperty(ref _freelancersCount, value);
        }

        public FreelancerViewModel(IUserService userService)
        {
            _userService = userService;
            _allFreelancers = new ObservableCollection<UserDTO>();
            _filteredFreelancers = new ObservableCollection<UserDTO>();
            LoadFreelancers();
        }

        private void LoadFreelancers()
        {
            var freelancers = _userService.GetAllFreelancers();
            _allFreelancers = new ObservableCollection<UserDTO>(freelancers);
            FilteredFreelancers = new ObservableCollection<UserDTO>(_allFreelancers);
            FreelancersCount = FilteredFreelancers.Count;
        }

        private void ApplyFilters()
        {
            if (_allFreelancers == null) return;

            var filtered = _allFreelancers.AsEnumerable();

            // Фильтр по поисковому тексту
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(f =>
                    (f.FullName?.Contains(SearchText) ?? false) ||
                    (f.Description?.Contains(SearchText) ?? false) ||
                    (f.PortfolioLink?.Contains(SearchText) ?? false));
            }

            // Фильтр по направлению (специализации)
            if (!string.IsNullOrWhiteSpace(SelectedDirection) && SelectedDirection != "Все направления")
            {
                filtered = filtered.Where(f =>
                    (f.Description?.Contains(SelectedDirection) ?? false));
            }

            // Фильтр по рейтингу
            if (!string.IsNullOrWhiteSpace(SelectedRating) && SelectedRating != "Любой рейтинг")
            {
                decimal minRating = 0;
                if (SelectedRating == "5 звезд") minRating = 5;
                else if (SelectedRating == "4+ звезды") minRating = 4;
                else if (SelectedRating == "3+ звезды") minRating = 3;

                filtered = filtered.Where(f => f.Rating >= minRating);
            }

            // Фильтр по опыту (на основе CompletedOrdersCount)
            if (!string.IsNullOrWhiteSpace(SelectedExperience) && SelectedExperience != "Любой опыт")
            {
                int minOrders = 0;
                if (SelectedExperience == "5+ лет") minOrders = 20;
                else if (SelectedExperience == "3-5 лет") minOrders = 10;
                else if (SelectedExperience == "1-3 года") minOrders = 5;
                else if (SelectedExperience == "До 1 года") minOrders = 0;

                filtered = filtered.Where(f => f.CompletedOrdersCount >= minOrders);
            }

            FilteredFreelancers = new ObservableCollection<UserDTO>(filtered);
            FreelancersCount = FilteredFreelancers.Count;
        }

        public void ResetFilters()
        {
            SearchText = string.Empty;
            SelectedDirection = "Все направления";
            SelectedRating = "Любой рейтинг";
            SelectedExperience = "Любой опыт";
            SelectedPrice = "Любая стоимость";
        }
    }
}