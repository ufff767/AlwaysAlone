using AlwaysAlone.Database;
using Microsoft.Win32;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace AlwaysAlone
{
    public partial class ProductsWindow : Window
    {
        private int selectedId = 0;

        private string imagePath = "";

        private string role;

        public ProductsWindow(string role)
        {
            InitializeComponent();

            this.role = role;

            LoadProducts();
            ConfigureAccess();
        }

        private void ConfigureAccess()
        {
            // USER

            if (role == "User")
            {
                rightPanel.Visibility =
                    Visibility.Collapsed;
            }

            // MANAGER

            if (role == "Manager")
            {
                btnDelete.Visibility =
                    Visibility.Collapsed;
            }

            // ADMIN / MANAGER

            if (role != "User")
            {
                btnBuy.Visibility =
                    Visibility.Collapsed;
            }
        }

        private void LoadProducts()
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
    Name,
    Description,
    Price,
    Quantity,
    ImagePath,

    CASE
        WHEN Quantity = 0 THEN 'Нет в наличии'
        WHEN Quantity < 5 THEN 'Мало'
        ELSE 'В наличии'
    END AS Status

FROM Products";

                    if (txtSearch.Text != "")
                    {
                        query +=
                            " WHERE Name LIKE @search";
                    }

                    SqlCommand command =
                        new SqlCommand(query, connection);

                    if (txtSearch.Text != "")
                    {
                        command.Parameters.AddWithValue(
                            "@search",
                            "%" + txtSearch.Text + "%");
                    }

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    DataTable table =
                        new DataTable();

                    adapter.Fill(table);

                    dgProducts.ItemsSource =
                        table.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnChooseImage_Click(
            object sender,
            RoutedEventArgs e)
        {
            OpenFileDialog dialog =
                new OpenFileDialog();

            dialog.Filter =
                "Images|*.png;*.jpg;*.jpeg";

            if (dialog.ShowDialog() == true)
            {
                imagePath =
                    dialog.FileName;

                imgProduct.Source =
                    new BitmapImage(
                        new Uri(imagePath));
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
INSERT INTO Products
(
    Name,
    Description,
    Price,
    Quantity,
    ImagePath
)
VALUES
(
    @name,
    @description,
    @price,
    @quantity,
    @imagePath
)";

                    SqlCommand command =
                        new SqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@name",
                        txtName.Text);

                    command.Parameters.AddWithValue(
                        "@description",
                        txtDescription.Text);

                    command.Parameters.AddWithValue("@price",
                        txtPrice.Text);

                    command.Parameters.AddWithValue(
                        "@quantity",
                        txtQuantity.Text);

                    command.Parameters.AddWithValue(
                        "@imagePath",
                        imagePath);

                    command.ExecuteNonQuery();

                    MessageBox.Show(
                        "Товар добавлен");

                    LoadProducts();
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
UPDATE Products
SET
    Name = @name,
    Description = @description,
    Price = @price,
    Quantity = @quantity,
    ImagePath = @imagePath
WHERE Id = @id";

                    SqlCommand command =
                        new SqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@name",
                        txtName.Text);

                    command.Parameters.AddWithValue(
                        "@description",
                        txtDescription.Text);

                    command.Parameters.AddWithValue(
                        "@price",
                        txtPrice.Text);

                    command.Parameters.AddWithValue(
                        "@quantity",
                        txtQuantity.Text);

                    command.Parameters.AddWithValue(
                        "@imagePath",
                        imagePath);

                    command.Parameters.AddWithValue(
                        "@id",
                        selectedId);

                    command.ExecuteNonQuery();

                    MessageBox.Show(
                        "Товар изменен");

                    LoadProducts();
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
                        "DELETE FROM Products WHERE Id=@id";

                    SqlCommand command =
                        new SqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@id",
                        selectedId);

                    command.ExecuteNonQuery();

                    MessageBox.Show(
                        "Товар удален");

                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBuy_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите товар");

                return;
            }

            DataRowView row =
                dgProducts.SelectedItem as DataRowView;

            string productName =
                row["Name"].ToString();

            MessageBox.Show(
                "Вы заказали: " + productName);
        }

        private void dgProducts_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (dgProducts.SelectedItem == null)
                return;

            DataRowView row =
                dgProducts.SelectedItem as DataRowView;

            if (row == null) return;

            selectedId =
                Convert.ToInt32(row["Id"]);

            txtName.Text =
                row["Name"].ToString();

            txtDescription.Text =
                row["Description"].ToString();

            txtPrice.Text =
                row["Price"].ToString();

            txtQuantity.Text =
                row["Quantity"].ToString();

            imagePath =
                row["ImagePath"].ToString();

            if (imagePath != "")
            {
                try
                {
                    imgProduct.Source =
                        new BitmapImage(
                            new Uri(imagePath));
                }
                catch
                {
                }
            }
        }

        private void txtSearch_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            LoadProducts();
        }
    }
}