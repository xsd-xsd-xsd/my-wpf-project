using System.Data.SqlClient;
using System.Windows;

namespace proj
{
    public partial class EditCarWindow : Window
    {
        private int carId;
        public bool IsSuccess { get; private set; } = false;

        public EditCarWindow(int id, string brand, string model, string discount, string store, string count)
        {
            InitializeComponent();
            carId = id;
            txtBrand.Text = brand;
            txtModel.Text = model;
            txtDiscount.Text = discount;
            txtStore.Text = store;
            txtCount.Text = count;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string brand = txtBrand.Text.Trim();
            string model = txtModel.Text.Trim();
            string discountStr = txtDiscount.Text.Trim();
            string store = txtStore.Text.Trim();
            string countStr = txtCount.Text.Trim();

            if (string.IsNullOrEmpty(brand) || string.IsNullOrEmpty(model))
            {
                MessageBox.Show("Фирма и Модель обязательны!");
                return;
            }

            // Парсим числовые значения
            decimal? discount = null;
            int? count = null;

            if (!string.IsNullOrEmpty(discountStr))
            {
                if (decimal.TryParse(discountStr.Replace("%", "").Trim(), out decimal discountValue))
                {
                    discount = discountValue;
                }
                else
                {
                    MessageBox.Show("Скидка должна быть числом!");
                    return;
                }
            }

            if (!string.IsNullOrEmpty(countStr))
            {
                if (int.TryParse(countStr, out int countValue))
                {
                    count = countValue;
                }
                else
                {
                    MessageBox.Show("Количество должно быть целым числом!");
                    return;
                }
            }

            try
            {
                using (var conn = App.GetConnection())
                {
                    conn.Open();
                    string sql = @"UPDATE Cars SET Brand=@brand, Model=@model, Discount=@discount, 
                                   Store=@store, Count=@count WHERE Id=@id";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@brand", brand);
                        cmd.Parameters.AddWithValue("@model", model);

                        if (discount.HasValue)
                            cmd.Parameters.AddWithValue("@discount", discount.Value);
                        else
                            cmd.Parameters.AddWithValue("@discount", System.DBNull.Value);

                        cmd.Parameters.AddWithValue("@store", string.IsNullOrEmpty(store) ? (object)System.DBNull.Value : store);

                        if (count.HasValue)
                            cmd.Parameters.AddWithValue("@count", count.Value);
                        else
                            cmd.Parameters.AddWithValue("@count", System.DBNull.Value);

                        cmd.Parameters.AddWithValue("@id", carId);
                        cmd.ExecuteNonQuery();
                    }
                }

                IsSuccess = true;
                MessageBox.Show("Изменения сохранены!");
                this.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка при сохранении изменений: {ex.Message}");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}