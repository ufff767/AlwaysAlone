using AlwaysAlone.Database;
using System;
using System.Data.SqlClient;
using System.Windows;

namespace AlwaysAlone
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = tbLogin.Text;
                string password = pbPassword.Password;
                string fullName = txtFullName.Text;

                if (login == "" ||
                    password == "" ||
                    fullName == "")
                {
                    MessageBox.Show("Заполните все поля");
                    return;
                }

                using (SqlConnection connection =
                    DbHelper.GetConnection())
                {
                    connection.Open();

                    string checkQuery =
                        "SELECT COUNT(*) FROM Users WHERE Login=@login";

                    SqlCommand checkCommand =
                        new SqlCommand(checkQuery, connection);

                    checkCommand.Parameters.AddWithValue(
                        "@login",
                        login);

                    int count =
                        (int)checkCommand.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show(
                            "Пользователь уже существует");

                        return;
                    }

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
    3
)";

                    SqlCommand command =
                        new SqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@login",
                        login);

                    command.Parameters.AddWithValue(
                        "@password",
                        password);

                    command.Parameters.AddWithValue(
                        "@fullName",
                        fullName);

                    command.ExecuteNonQuery();

                    MessageBox.Show(
                        "Регистрация успешна");

                    LoginWindow loginWindow =
                        new LoginWindow();

                    loginWindow.Show();

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBack_Click(
            object sender,
            RoutedEventArgs e)
        {
            LoginWindow loginWindow =
                new LoginWindow();

            loginWindow.Show();

            this.Close();
        }
    }
}