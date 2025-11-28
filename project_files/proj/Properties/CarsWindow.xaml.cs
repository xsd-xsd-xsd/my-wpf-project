using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Data;

namespace proj
{
    public partial class CarsWindow : Window
    {
        private List<Car> cars;

        public CarsWindow()
        {
            InitializeComponent();
            LoadCars();
        }

        private void LoadCars()
        {
            try
            {
                using (var conn = App.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT Id, Brand, Model, Discount, Store, Count FROM Cars";
                    using (var cmd = new System.Data.SqlClient.SqlCommand(sql, conn))
                    using (var adapter = new System.Data.SqlClient.SqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        cars = new List<Car>();

                        foreach (DataRow row in dataTable.Rows)
                        {
                            var car = new Car
                            {
                                Id = row["Id"] != System.DBNull.Value ? System.Convert.ToInt32(row["Id"]) : 0,
                                Brand = row["Brand"] != System.DBNull.Value ? row["Brand"].ToString() : "",
                                Model = row["Model"] != System.DBNull.Value ? row["Model"].ToString() : "",
                                Store = row["Store"] != System.DBNull.Value ? row["Store"].ToString() : ""
                            };

                            // Обработка Discount
                            if (row["Discount"] != System.DBNull.Value)
                            {
                                if (decimal.TryParse(row["Discount"].ToString().Replace("%", ""), out decimal discountValue))
                                {
                                    car.Discount = discountValue;
                                }
                            }

                            // Обработка Count
                            if (row["Count"] != System.DBNull.Value)
                            {
                                if (int.TryParse(row["Count"].ToString(), out int countValue))
                                {
                                    car.Count = countValue;
                                }
                            }

                            cars.Add(car);
                        }
                    }
                }

                dgCars.ItemsSource = null; // Сначала очищаем
                dgCars.ItemsSource = cars; // Затем устанавливаем новый источник
                txtStatus.Text = $"Всего машин: {cars.Count}";
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
                // Демо-данные для тестирования
                cars = new List<Car>
                {
                    new Car{ Id=1, Brand="Toyota", Model="Corolla", Discount=10m, Store="Магазин1", Count=5},
                    new Car{ Id=2, Brand="Honda", Model="Civic", Discount=5m, Store="Магазин2", Count=3}
                };
                dgCars.ItemsSource = null;
                dgCars.ItemsSource = cars;
                txtStatus.Text = $"Всего машин: {cars.Count} (демо-данные)";
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddCarWindow addWindow = new AddCarWindow();
            addWindow.Owner = this;
            addWindow.ShowDialog();

            // Обновляем данные только если добавление было успешным
            if (addWindow.IsSuccess)
            {
                LoadCars();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgCars.SelectedItem is Car selectedCar)
            {
                EditCarWindow editWindow = new EditCarWindow(
                    selectedCar.Id,
                    selectedCar.Brand,
                    selectedCar.Model,
                    selectedCar.Discount?.ToString() ?? "",
                    selectedCar.Store,
                    selectedCar.Count?.ToString() ?? ""
                );
                editWindow.Owner = this;
                editWindow.ShowDialog();

                // Обновляем данные только если редактирование было успешным
                if (editWindow.IsSuccess)
                {
                    LoadCars();
                }
            }
            else
            {
                MessageBox.Show("Выберите машину для редактирования!");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgCars.SelectedItem is Car selectedCar)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"Удалить машину {selectedCar.Brand} {selectedCar.Model}?",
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
                            string sql = "DELETE FROM Cars WHERE Id = @id";
                            using (var cmd = new System.Data.SqlClient.SqlCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", selectedCar.Id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        LoadCars(); // Обновляем данные после удаления
                        MessageBox.Show("Машина удалена!");
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите машину для удаления!");
            }
        }
    }
}