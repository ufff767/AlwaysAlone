using System.Windows;

namespace AlwaysAlone
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                string login =
                    txtLogin.Text;

                string password =
                    txtPassword.Password;

                // ADMIN

                if (login == "admin" &&
                    password == "admin")
                {
                    DashboardWindow dashboard =
                        new DashboardWindow("Admin");

                    dashboard.Show();

                    this.Close();

                    return;
                }

                // MANAGER

                if (login == "manager" &&
                    password == "manager")
                {
                    DashboardWindow dashboard =
                        new DashboardWindow("Manager");

                    dashboard.Show();

                    this.Close();

                    return;
                }

                // USER

                if (login == "user" &&
                    password == "user")
                {
                    DashboardWindow dashboard =
                        new DashboardWindow("User");

                    dashboard.Show();

                    this.Close();

                    return;
                }

                MessageBox.Show(
                    "Неверный логин или пароль");
            }
            catch
            {
                MessageBox.Show(
                    "Ошибка авторизации");
            }
        }

        private void btnRegister_Click(
            object sender,
            RoutedEventArgs e)
        {
            RegisterWindow registerWindow =
                new RegisterWindow();

            registerWindow.Show();

            this.Close();
        }
    }
}