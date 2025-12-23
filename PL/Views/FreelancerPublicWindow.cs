using FreelancePlatform.DAL.Repositories;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FreelancePlatform.PL.Views
{
    public partial class FreelancerPublicWindow : Window
    {
        public FreelancerPublicWindow()
        {
            InitializeComponent();
        }

        private void HireFreelancerButton_Click(object sender, RoutedEventArgs e)
        {
            // Логика найма фрилансера
            MessageBox.Show("Функция найма фрилансера");
        }

        private void MessageButton_Click(object sender, RoutedEventArgs e)
        {
            // Логика отправки сообщения
            MessageBox.Show("Функция отправки сообщения");
        }

        private void ReviewsButton_Click(object sender, RoutedEventArgs e)
        {
            // Логика просмотра отзывов
            MessageBox.Show("Функция просмотра отзывов");
        }

        private void CreateOrderButton_Click(object sender, RoutedEventArgs e)
        {
            // Логика создания заказа
            MessageBox.Show("Функция создания заказа");
        }
        public void LoadFreelancer(int freelancerId, IUnitOfWork unitOfWork)
        {
            var freelancer = unitOfWork.Users.Get(freelancerId);
            if (freelancer != null)
            {
                // Основная информация
                FreelancerNameText.Text = freelancer.FullName ?? "Не указано";
                FreelancerUsernameText.Text = freelancer.Username ?? "Не указано";
                FreelancerEmailText.Text = freelancer.Email ?? "Не указано";
                FreelancerDescriptionText.Text = freelancer.Description ?? "Описание отсутствует";

                // Портфолио
                if (!string.IsNullOrEmpty(freelancer.PortfolioLink))
                {
                    FreelancerPortfolioLinkText.Text = freelancer.PortfolioLink;
                    FreelancerPortfolioLinkText.MouseLeftButtonDown += (s, e) =>
                    {
                        try
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = freelancer.PortfolioLink,
                                UseShellExecute = true
                            });
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Не удалось открыть ссылку: {ex.Message}");
                        }
                    };
                }
                else
                {
                    FreelancerPortfolioLinkText.Text = "Портфолио отсутствует";
                }

                // Рейтинг
                FreelancerRatingText.Text = freelancer.Rating.ToString("0.0");

                // Статистика
                // Например, если Completed = 2
                var completedCount = unitOfWork.Orders
                    .Find(o => o.FreelancerId == freelancerId && o.Status == 2)
                    .Count();
                FreelancerCompletedOrdersText.Text = completedCount.ToString();


                FreelancerResponsesText.Text = freelancer.ResponsesCount.ToString();

                FreelancerRegistrationDateText.Text = freelancer.RegistrationDate.HasValue
                    ? freelancer.RegistrationDate.Value.ToString("dd.MM.yyyy")
                    : "Не указано";

                // Можно добавить дополнительные поля при необходимости
                // Например, LastActivity, Balance и т.д.
            }
            else
            {
                MessageBox.Show("Фрилансер не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void PortfolioLinkText_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Открытие портфолио в браузере
            if (sender is TextBlock textBlock && !string.IsNullOrEmpty(textBlock.Text))
            {
                try
                {
                    System.Diagnostics.Process.Start(textBlock.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось открыть ссылку: {ex.Message}");
                }
            }
        }
    }
}