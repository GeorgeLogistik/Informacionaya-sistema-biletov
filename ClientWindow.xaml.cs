using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class ClientWindow : Window
    {
        private readonly User _currentUser;
        private readonly TourRepository _tourRepository = new TourRepository();
        private readonly BookingRepository _bookingRepository = new BookingRepository();

        public ClientWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            WelcomeTextBlock.Text = $"Ласкаво просимо, {user.FullName}!";
            LoadData();
        }

        private void LoadData()
        {
            ToursDataGrid.ItemsSource = _tourRepository.GetAll();
            BookingsDataGrid.ItemsSource = _bookingRepository.GetByUser(_currentUser.UserId);
        }

        private void BookButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedTour = ToursDataGrid.SelectedItem as Tour;
            if (selectedTour == null)
            {
                MessageBox.Show("Оберіть тур для бронювання.", "Увага");
                return;
            }

            if (!int.TryParse(PeopleCountTextBox.Text, out int peopleCount) || peopleCount <= 0)
            {
                MessageBox.Show("Введіть коректну кількість осіб.", "Увага");
                return;
            }

            if (selectedTour.SeatsLeft < peopleCount)
            {
                MessageBox.Show($"Недостатньо місць. Доступно: {selectedTour.SeatsLeft}", "Увага");
                return;
            }

            var booking = new Booking
            {
                UserId = _currentUser.UserId,
                TourId = selectedTour.TourId,
                BookingDate = DateTime.Now.ToString("yyyy-MM-dd"),
                PeopleCount = peopleCount,
                TotalPrice = selectedTour.Price * peopleCount,
                Status = "Очікує"
            };

            _bookingRepository.Add(booking);
            MessageBox.Show("Бронювання успішно оформлено!", "Успіх");
            LoadData();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
