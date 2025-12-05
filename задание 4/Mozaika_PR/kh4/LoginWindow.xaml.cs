using System.Windows;

namespace MosaicSystem
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            var user = Auth.UserSession.Authenticate(login, password);
            if (user == null)
            {
                ErrorTextBlock.Text = "Неверный логин или пароль.";
                return;
            }

            var main = new MainWindow(user);
            main.Show();
            Close();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}


