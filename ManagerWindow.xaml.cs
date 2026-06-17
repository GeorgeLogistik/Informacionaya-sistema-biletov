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
    public partial class ManagerWindow : Window
    {
        private readonly User _currentUser;
        private readonly BookingRepository _bookingRepository = new BookingRepository();

        public ManagerWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            WelcomeTextBlock.Text = $"Менеджер: {user.FullName}";
            LoadData();
        }

        private void LoadData()
        {
            BookingsDataGrid.ItemsSource = _bookingRepository.GetAll();
        }

        private void ApplyStatusButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedBooking = BookingsDataGrid.SelectedItem as Booking;
            if (selectedBooking == null)
            {
                MessageBox.Show("Оберіть бронювання.", "Увага");
                return;
            }

            var selectedStatus = StatusComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem;
            if (selectedStatus == null)
            {
                MessageBox.Show("Оберіть статус.", "Увага");
                return;
            }

            _bookingRepository.UpdateStatus(selectedBooking.BookingId, selectedStatus.Content.ToString());
            MessageBox.Show("Статус оновлено!", "Успіх");
            LoadData();
        }

        private void DeleteBookingButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedBooking = BookingsDataGrid.SelectedItem as Booking;
            if (selectedBooking == null)
            {
                MessageBox.Show("Оберіть бронювання.", "Увага");
                return;
            }

            var result = MessageBox.Show("Ви впевнені, що хочете скасувати бронювання?",
                "Підтвердження", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                _bookingRepository.Delete(selectedBooking.BookingId);
                MessageBox.Show("Бронювання скасовано.", "Успіх");
                LoadData();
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
