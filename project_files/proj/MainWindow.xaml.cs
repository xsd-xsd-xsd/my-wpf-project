using proj;
using System.Data.SqlClient;
using System.Windows;

namespace proj
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                txtStatus.Text = "Введите логин и пароль!";
                return;
            }

            try
            {
                using (var conn = App.GetConnection())
                {
                    conn.Open();

                    // Исправленный SQL запрос с правильными названиями таблиц и столбцов
                    string sql = @"
                        SELECT r.role_name 
                        FROM users u 
                        INNER JOIN roles r ON u.role_id = r.id 
                        WHERE u.username = @username AND u.password = @password";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", login);
                        cmd.Parameters.AddWithValue("@password", password);

                        var roleObj = cmd.ExecuteScalar();

                        if (roleObj == null)
                        {
                            txtStatus.Text = "Неверный логин или пароль!";
                            return;
                        }

                        string role = roleObj.ToString();

                        // Открываем UsersWindow с ролью
                        UsersWindow usersWindow = new UsersWindow(role);
                        usersWindow.Show();
                        this.Close();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка при подключении к базе: {ex.Message}");
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно регистрации
            AddUserWindow registerWindow = new AddUserWindow();
            registerWindow.Owner = this;
            registerWindow.ShowDialog();
        }
    }
}