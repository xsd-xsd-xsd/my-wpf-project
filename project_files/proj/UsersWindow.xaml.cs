using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace proj
{
    public partial class UsersWindow : Window
    {
        private List<User> users;
        private string currentRole;

        public UsersWindow(string role)
        {
            InitializeComponent();
            currentRole = role;
            LoadUsers();
            InitializeSortFields();
        }

        private void LoadUsers()
        {
            try
            {
                // Загрузка из базы данных
                using (var conn = App.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT u.id, u.username, r.role_name 
                        FROM users u 
                        INNER JOIN roles r ON u.role_id = r.id";

                    using (var cmd = new System.Data.SqlClient.SqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        users = new List<User>();
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                Id = reader.GetInt32(0),
                                Login = reader.GetString(1),
                                Role = reader.GetString(2)
                            });
                        }
                    }
                }
            }
            catch (System.Exception)
            {
                // Пример данных, если база недоступна
                users = new List<User>
                {
                    new User { Id = 1, Login = "admin", Role = "Администратор"},
                    new User { Id = 2, Login = "moder", Role = "Модератор"},
                    new User { Id = 3, Login = "user1", Role = "Пользователь"},
                    new User { Id = 4, Login = "user2", Role = "Пользователь"}
                };
            }

            ApplyRoleFilter();
        }

        private void InitializeSortFields()
        {
            cmbSortFields.Items.Add("Логин");
            cmbSortFields.Items.Add("Роль");
            cmbSortFields.SelectedIndex = 0;
        }

        private void ApplyRoleFilter()
        {
            IEnumerable<User> filteredUsers = users;

            if (currentRole == "Пользователь")
                filteredUsers = users.Where(u => u.Role == "Пользователь");
            else if (currentRole == "Модератор")
                filteredUsers = users.Where(u => u.Role != "Администратор");

            dgUsers.ItemsSource = null; // Сначала очищаем
            dgUsers.ItemsSource = filteredUsers.ToList(); // Затем устанавливаем новый источник
            txtStatus.Text = $"Всего пользователей: {filteredUsers.Count()}";
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = searchTextBox.Text.ToLower();
            var filteredUsers = users.Where(u => u.Login.ToLower().Contains(filter));

            // Применяем фильтр по роли к результатам поиска
            if (currentRole == "Пользователь")
                filteredUsers = filteredUsers.Where(u => u.Role == "Пользователь");
            else if (currentRole == "Модератор")
                filteredUsers = filteredUsers.Where(u => u.Role != "Администратор");

            dgUsers.ItemsSource = null;
            dgUsers.ItemsSource = filteredUsers.ToList();
        }

        private void ResetSearch_Click(object sender, RoutedEventArgs e)
        {
            searchTextBox.Text = "";
            ApplyRoleFilter();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddUserWindow addWindow = new AddUserWindow();
            addWindow.Owner = this;
            addWindow.ShowDialog();

            // Обновляем данные только если добавление было успешным
            if (addWindow.IsSuccess)
            {
                LoadUsers();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selected)
            {
                EditUserWindow editWindow = new EditUserWindow(selected.Id, selected.Login, selected.Role);
                editWindow.Owner = this;
                editWindow.ShowDialog();

                // Обновляем данные только если редактирование было успешным
                if (editWindow.IsSuccess)
                {
                    LoadUsers();
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для редактирования!");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selected)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"Удалить пользователя {selected.Login}?",
                    "Удаление",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var conn = App.GetConnection())
                        {
                            conn.Open();
                            string sql = "DELETE FROM users WHERE id = @id";
                            using (var cmd = new System.Data.SqlClient.SqlCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", selected.Id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        LoadUsers(); // Обновляем данные после удаления
                        MessageBox.Show("Пользователь удален!");
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для удаления!");
            }
        }

        private void BtnCars_Click(object sender, RoutedEventArgs e)
        {
            CarsWindow carsWindow = new CarsWindow();
            carsWindow.Owner = this;
            carsWindow.Show();
        }

        private void BtnSort_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.ItemsSource == null) return;

            var usersList = dgUsers.Items.Cast<User>().ToList();
            string sortField = cmbSortFields.SelectedItem?.ToString();

            IEnumerable<User> sortedUsers = usersList;

            if (rbAsc.IsChecked == true)
            {
                sortedUsers = sortField == "Логин" ?
                    usersList.OrderBy(u => u.Login) :
                    usersList.OrderBy(u => u.Role);
            }
            else
            {
                sortedUsers = sortField == "Логин" ?
                    usersList.OrderByDescending(u => u.Login) :
                    usersList.OrderByDescending(u => u.Role);
            }

            dgUsers.ItemsSource = null;
            dgUsers.ItemsSource = sortedUsers.ToList();
        }
    }

    // Модель пользователя - добавьте этот класс в конец файла
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Role { get; set; }
    }
}