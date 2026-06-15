using System.Windows;

namespace AlwaysAlone
{
    public partial class DashboardWindow : Window
    {
        private string role;

        public DashboardWindow(string role)
        {
            InitializeComponent();

            this.role = role;

            ConfigureAccess();
        }

        private void ConfigureAccess()
        {
            if (role == "User")
            {
                btnStats.Visibility =
                    Visibility.Collapsed;

                btnUsers.Visibility =
                    Visibility.Collapsed;
            }

            if (role == "Manager")
            {
                btnUsers.Visibility =
                    Visibility.Collapsed;
            }
        }

        private void btnProducts_Click(
            object sender,
            RoutedEventArgs e)
        {
            ProductsWindow window =
                new ProductsWindow(role);

            window.Show();
        }

        private void btnOrders_Click(
            object sender,
            RoutedEventArgs e)
        {
            OrdersWindow window =
                new OrdersWindow(role);

            window.Show();
        }

        private void btnUsers_Click(
            object sender,
            RoutedEventArgs e)
        {
            UsersWindow window =
                new UsersWindow();

            window.Show();
        }

        private void btnStats_Click(
            object sender,
            RoutedEventArgs e)
        {
            StatsWindow window =
                new StatsWindow();

            window.Show();
        }

        private void btnLogout_Click(
            object sender,
            RoutedEventArgs e)
        {
            LoginWindow window =
                new LoginWindow();

            window.Show();

            this.Close();
        }
    }
}