using AlwaysAlone.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace AlwaysAlone
{
    public partial class UsersWindow : Window
    {
        private int selectedId = 0;

        public UsersWindow()
        {
            InitializeComponent();

            LoadUsers();
            LoadRoles();
        }

        private void LoadUsers()
        {
            try
            {
                using (SqlConnection connection =
                    DbHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
SELECT
    Users.Id,
    Users.Login,
    Users.Password,
    Users.FullName,
    Roles.Name AS Role
FROM Users
INNER JOIN Roles
ON Users.RoleId = Roles.Id";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection);

                    DataTable table =
                        new DataTable();

                    adapter.Fill(table);

                    dgUsers.ItemsSource =
                        table.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadRoles()
        {
            try
            {
                using (SqlConnection connection =
                    DbHelper.GetConnection())
                {
                    connection.Open();

                    string query =
                        "SELECT Id, Name FROM Roles";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection);

                    DataTable table =
                        new DataTable();

                    adapter.Fill(table);

                    cmbRoles.ItemsSource = null;
                    cmbRoles.Items.Clear();

                    cmbRoles.ItemsSource =
                        table.DefaultView;

                    cmbRoles.DisplayMemberPath =
                        "Name";

                    cmbRoles.SelectedValuePath =
                        "Id";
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
INSERT INTO Users
(
    Login,
    Password,
    FullName,
    RoleId
)
VALUES
(
    @login,
    @password,
    @fullName,
    @roleId
)";

                    SqlCommand command =
                        new SqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@login",
                        txtLogin.Text);

                    command.Parameters.AddWithValue(
                        "@password",
                        txtPassword.Text);

                    command.Parameters.AddWithValue(
                        "@fullName",
                        txtFullName.Text);

                    command.Parameters.AddWithValue(
                        "@roleId",
                        cmbRoles.SelectedValue);

                    command.ExecuteNonQuery();

                    MessageBox.Show(
                        "Пользователь добавлен");

                    LoadUsers();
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
UPDATE Users
SET
    Login =@login,
    Password = @password,
    FullName = @fullName,
    RoleId = @roleId
WHERE Id = @id";

                    SqlCommand command =
                        new SqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@login",
                        txtLogin.Text);

                    command.Parameters.AddWithValue(
                        "@password",
                        txtPassword.Text);

                    command.Parameters.AddWithValue(
                        "@fullName",
                        txtFullName.Text);

                    command.Parameters.AddWithValue(
                        "@roleId",
                        cmbRoles.SelectedValue);

                    command.Parameters.AddWithValue(
                        "@id",
                        selectedId);

                    command.ExecuteNonQuery();

                    MessageBox.Show(
                        "Пользователь изменен");

                    LoadUsers();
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
                        "DELETE FROM Users WHERE Id=@id";

                    SqlCommand command =
                        new SqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@id",
                        selectedId);

                    command.ExecuteNonQuery();

                    MessageBox.Show(
                        "Пользователь удален");

                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgUsers_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (dgUsers.SelectedItem == null)
                return;

            DataRowView row =
                dgUsers.SelectedItem as DataRowView;

            if (row == null)
                return;

            selectedId =
                Convert.ToInt32(row["Id"]);

            txtLogin.Text =
                row["Login"].ToString();

            txtPassword.Text =
                row["Password"].ToString();

            txtFullName.Text =
                row["FullName"].ToString();
        }
    }
}