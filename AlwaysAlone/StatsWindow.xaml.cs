using AlwaysAlone.Database;
using System;
using System.Data.SqlClient;
using System.Windows;

namespace AlwaysAlone
{
    public partial class StatsWindow : Window
    {
        public StatsWindow()
        {
            InitializeComponent();

            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                using (SqlConnection connection =
                    DbHelper.GetConnection())
                {
                    connection.Open();

                    // ТОВАРЫ

                    SqlCommand productsCommand =
                        new SqlCommand(
                            "SELECT COUNT(*) FROM Products",
                            connection);

                    txtProductsCount.Text =
                        productsCommand
                        .ExecuteScalar()
                        .ToString();

                    // ЗАКАЗЫ

                    SqlCommand ordersCommand =
                        new SqlCommand(
                            "SELECT COUNT(*) FROM Orders",
                            connection);

                    txtOrdersCount.Text =
                        ordersCommand
                        .ExecuteScalar()
                        .ToString();

                    // ПОЛЬЗОВАТЕЛИ

                    SqlCommand usersCommand =
                        new SqlCommand(
                            "SELECT COUNT(*) FROM Users",
                            connection);

                    txtUsersCount.Text =
                        usersCommand
                        .ExecuteScalar()
                        .ToString();

                    // СУММА ТОВАРОВ

                    SqlCommand totalCommand =
                        new SqlCommand(
                            "SELECT ISNULL(SUM(Price * Quantity),0) FROM Products",
                            connection);

                    txtTotalPrice.Text =
                        totalCommand
                        .ExecuteScalar()
                        .ToString() + " ₽";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}