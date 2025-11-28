using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows;

namespace proj
{
    public partial class AddUserWindow : Window
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["DebConnection"].ConnectionString;
        public bool IsSuccess { get; private set; } = false;

        public AddUserWindow()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void LoadRoles()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT role_name FROM roles", conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        cmbRole.Items.Add(reader["role_name"].ToString());
                    }
                }
                if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки ролей: " + ex.Message);
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password.Trim();
            string confirmPassword = txtConfirmPassword.Password.Trim();
            string role = cmbRole.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Проверка на существующего пользователя
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM users WHERE username=@username", conn);
                    checkCmd.Parameters.AddWithValue("@username", username);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует.");
                        return;
                    }

                    // Получение id роли
                    SqlCommand roleCmd = new SqlCommand("SELECT id FROM roles WHERE role_name=@role", conn);
                    roleCmd.Parameters.AddWithValue("@role", role);
                    int roleId = (int)roleCmd.ExecuteScalar();

                    // Вставка пользователя
                    SqlCommand insertCmd = new SqlCommand("INSERT INTO users (username,password,role_id) VALUES (@username,@password,@roleId)", conn);
                    insertCmd.Parameters.AddWithValue("@username", username);
                    insertCmd.Parameters.AddWithValue("@password", password);
                    insertCmd.Parameters.AddWithValue("@roleId", roleId);
                    insertCmd.ExecuteNonQuery();

                    IsSuccess = true;
                    MessageBox.Show("Пользователь добавлен!");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}