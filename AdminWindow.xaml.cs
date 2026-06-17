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
    public partial class AdminWindow : Window
    {
        private readonly User _currentUser;
        private readonly TourRepository _tourRepository = new TourRepository();
        private readonly UserRepository _userRepository = new UserRepository();
        private readonly BookingRepository _bookingRepository = new BookingRepository();

        public AdminWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            WelcomeTextBlock.Text = $"Адміністратор: {user.FullName}";
            LoadData();
        }

        private void LoadData()
        {
            ToursDataGrid.ItemsSource = _tourRepository.GetAll();
            UsersDataGrid.ItemsSource = _userRepository.GetAll();
            AllBookingsDataGrid.ItemsSource = _bookingRepository.GetAll();
        }

        private void AddTourButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TourTitleBox.Text) || TourTitleBox.Text == "Назва туру")
            {
                MessageBox.Show("Введіть назву туру.", "Увага");
                return;
            }

            if (!double.TryParse(TourPriceBox.Text, out double price))
            {
                MessageBox.Show("Введіть коректну ціну.", "Увага");
                return;
            }

            if (!int.TryParse(TourSeatsBox.Text, out int seats))
            {
                MessageBox.Show("Введіть коректну кількість місць.", "Увага");
                return;
            }

            var tour = new Tour
            {
                Title = TourTitleBox.Text,
                Country = TourCountryBox.Text,
                Price = price,
                Hotel = TourHotelBox.Text,
                DateStart = TourDateStartBox.Text,
                DateEnd = TourDateEndBox.Text,
                SeatsTotal = seats,
                SeatsLeft = seats,
                Description = ""
            };

            _tourRepository.Add(tour);
            MessageBox.Show("Тур додано!", "Успіх");
            LoadData();
        }

        private void DeleteTourButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedTour = ToursDataGrid.SelectedItem as Tour;
            if (selectedTour == null)
            {
                MessageBox.Show("Оберіть тур для видалення.", "Увага");
                return;
            }

            var result = MessageBox.Show($"Видалити тур '{selectedTour.Title}'?",
                "Підтвердження", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                _tourRepository.Delete(selectedTour.TourId);
                MessageBox.Show("Тур видалено.", "Успіх");
                LoadData();
            }
        }

        private void DeleteUserButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedUser = UsersDataGrid.SelectedItem as User;
            if (selectedUser == null)
            {
                MessageBox.Show("Оберіть користувача для видалення.", "Увага");
                return;
            }

            if (selectedUser.UserId == _currentUser.UserId)
            {
                MessageBox.Show("Не можна видалити власний акаунт.", "Увага");
                return;
            }

            var result = MessageBox.Show($"Видалити користувача '{selectedUser.FullName}'?",
                "Підтвердження", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                _userRepository.Delete(selectedUser.UserId);
                MessageBox.Show("Користувача видалено.", "Успіх");
                LoadData();
            }
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            var tb = sender as TextBox;
            if (tb != null && tb.Foreground == System.Windows.Media.Brushes.Gray)
            {
                tb.Text = "";
                tb.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var tb = sender as TextBox;
            if (tb != null && string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Foreground = System.Windows.Media.Brushes.Gray;
                tb.Text = (string)tb.Tag;
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
