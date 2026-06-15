using AlwaysAlone.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace AlwaysAlone
{
    public partial class OrdersWindow : Window
    {
        private int selectedId = 0;

        private string role;

        public OrdersWindow(string role)
        {
            InitializeComponent();

            this.role = role;

            LoadOrders();
            ConfigureAccess();
        }

        private void ConfigureAccess()
        {
            // Обычный пользователь

            if (role == "User")
            {
                btnAdd.Visibility =
                    Visibility.Collapsed;

                btnUpdate.Visibility =
                    Visibility.Collapsed;

                btnDelete.Visibility =
                    Visibility.Collapsed;
            }

            // Менеджер

            if (role == "Manager")
            {
                btnDelete.Visibility =
                    Visibility.Collapsed;
            }
        }

        private void LoadOrders()
        {
            try
            {
                using (SqlConnection connection =
                    DbHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
SELECT
    Id,
    CustomerName,
    ProductName,
    Quantity,
    OrderDate,
    Status
FROM Orders";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection);

                    DataTable table =
                        new DataTable();

                    adapter.Fill(table);

                    dgOrders.ItemsSource =
                        table.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAdd_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                using (SqlConnection connection =
                    DbHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
INSERT INTO Orders
(
    CustomerName,
    ProductName,
    Quantity,
    OrderDate,
    Status
)
VALUES
(
    @customerName,
    @productName,
    @quantity,
    @orderDate,
    @status
)";

                    SqlCommand command =
                        new SqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@customerName",
                        txtCustomerName.Text);

                    command.Parameters.AddWithValue(
                        "@productName",
                        txtProductName.Text);

                    command.Parameters.AddWithValue(
                        "@quantity",
                        txtQuantity.Text);

                    command.Parameters.AddWithValue(
                        "@orderDate",
                        dpOrderDate.SelectedDate);

                    command.Parameters.AddWithValue(
                        "@status",
                        cmbStatus.Text);

                    command.ExecuteNonQuery();

                    MessageBox.Show(
                        "Заказ добавлен");

                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                using (SqlConnection connection =
                    DbHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
UPDATE Orders
SET
    CustomerName = @customerName,
    ProductName = @productName,
    Quantity = @quantity,
    OrderDate = @orderDate,
    Status = @status
WHERE Id = @id";

                    SqlCommand command =
                        new SqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@customerName",
                        txtCustomerName.Text);

                    command.Parameters.AddWithValue(
                        "@productName",
                        txtProductName.Text);

                    command.Parameters.AddWithValue(
                        "@quantity",
                        txtQuantity.Text);

                    command.Parameters.AddWithValue(
                        "@orderDate",
                        dpOrderDate.SelectedDate);

                    command.Parameters.AddWithValue(
                        "@status",
                        cmbStatus.Text);

                    command.Parameters.AddWithValue(
                        "@id",
                        selectedId);

                    command.ExecuteNonQuery();

                    MessageBox.Show(
                        "Заказ изменен");

                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                using (SqlConnection connection =
                    DbHelper.GetConnection())
                {
                    connection.Open();

                    string query =
                        "DELETE FROM Orders WHERE Id=@id";

                    SqlCommand command =
                        new SqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@id",
                        selectedId);

                    command.ExecuteNonQuery();

                    MessageBox.Show(
                        "Заказ удален");

                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgOrders_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (dgOrders.SelectedItem == null)
                return;

            DataRowView row =
                dgOrders.SelectedItem as DataRowView;

            if (row == null)
                return;

            selectedId =
                Convert.ToInt32(row["Id"]);

            txtCustomerName.Text =
                row["CustomerName"].ToString();

            txtProductName.Text =
                row["ProductName"].ToString();

            txtQuantity.Text =
                row["Quantity"].ToString();

            cmbStatus.Text =
                row["Status"].ToString();

            try
            {
                dpOrderDate.SelectedDate =
                    Convert.ToDateTime(
                        row["OrderDate"]);
            }
            catch
            {
            }
        }
    }
}
