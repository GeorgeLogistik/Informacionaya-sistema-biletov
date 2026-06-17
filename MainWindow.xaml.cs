using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private readonly UserRepository _userRepository = new UserRepository();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ErrorTextBlock.Text = "Введіть логін та пароль.";
                return;
            }

            var user = _userRepository.Login(login, password);

            if (user == null)
            {
                ErrorTextBlock.Text = "Невірний логін або пароль.";
                return;
            }

            Window targetWindow;

            switch (user.Role)
            {
                case "Admin":
                    targetWindow = new AdminWindow(user);
                    break;
                case "Manager":
                    targetWindow = new ManagerWindow(user);
                    break;
                case "Client":
                    targetWindow = new ClientWindow(user);
                    break;
                default:
                    ErrorTextBlock.Text = "Невідома роль користувача.";
                    return;
            }

            targetWindow.Show();
            this.Close();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.ShowDialog();
        }
    }
}