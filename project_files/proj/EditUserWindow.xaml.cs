using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows;

namespace proj
{
    public partial class EditUserWindow : Window
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["DebConnection"].ConnectionString;
        private int userId;
        public bool IsSuccess { get; private set; } = false;

        public EditUserWindow(int id, string username, string role)
        {
            InitializeComponent();
            userId = id;
            txtUsername.Text = username;
            LoadRoles(role);
        }

        private void LoadRoles(string selectedRole)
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
                cmbRole.SelectedItem = selectedRole;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки ролей: " + ex.Message);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string role = cmbRole.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Получение id роли
                    SqlCommand roleCmd = new SqlCommand("SELECT id FROM roles WHERE role_name=@role", conn);
                    roleCmd.Parameters.AddWithValue("@role", role);
                    int roleId = (int)roleCmd.ExecuteScalar();

                    // Обновление пользователя
                    SqlCommand updateCmd = new SqlCommand("UPDATE users SET username=@username, role_id=@roleId WHERE id=@id", conn);
                    updateCmd.Parameters.AddWithValue("@username", username);
                    updateCmd.Parameters.AddWithValue("@roleId", roleId);
                    updateCmd.Parameters.AddWithValue("@id", userId);
                    updateCmd.ExecuteNonQuery();

                    IsSuccess = true;
                    MessageBox.Show("Данные пользователя обновлены!");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}