using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PartnerManagementSystem
{
    public partial class PartnerEditForm : Form
    {
        private string connectionString = @"Data Source=WIN-E35DNA7AABF\SQLEXPRESS;Initial Catalog=УП;Integrated Security=True";
        private int partnerId;
        private bool isEditMode;

        public PartnerEditForm()
        {
            InitializeComponent();
            isEditMode = false;
            InitializeForm();
            LoadPartnerTypes();
        }

        public PartnerEditForm(int partnerId) : this()
        {
            this.partnerId = partnerId;
            isEditMode = true;
            this.Text = "Редактирование партнера";
            LoadPartnerData();
        }

        private void InitializeForm()
        {
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // Стилизация заголовка
            lblTitle.ForeColor = Color.FromArgb(103, 186, 128);
            lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            // Стилизация кнопок
            StyleButton(btnSave);
            StyleButton(btnCancel);

            // Настройка числового поля рейтинга
            nudRating.Minimum = 0;
            nudRating.Maximum = 100;
        }

        private void StyleButton(Button button)
        {
            button.BackColor = Color.FromArgb(103, 186, 128);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(85, 160, 105);
        }

        private void LoadPartnerTypes()
        {
            try
            {
                // Статические типы партнеров, можно заменить на загрузку из БД
                cmbPartnerType.Items.AddRange(new object[] {
                    "Поставщик",
                    "Покупатель",
                    "Дистрибьютор",
                    "Розничный партнер",
                    "Оптовый партнер",
                    "Стратегический партнер"
                });
                cmbPartnerType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов партнеров: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPartnerData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT 
                            company_name,
                            partner_type,
                            rating,
                            legal_address,
                            director_name,
                            phone,
                            email
                        FROM Партнеры 
                        WHERE partner_id = @PartnerId";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@PartnerId", partnerId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtCompanyName.Text = reader["company_name"].ToString();

                            // Установка типа партнера
                            string partnerType = reader["partner_type"].ToString();
                            cmbPartnerType.SelectedItem = partnerType ?? "Поставщик";

                            nudRating.Value = reader["rating"] != DBNull.Value ?
                                Convert.ToInt32(reader["rating"]) : 0;

                            txtAddress.Text = reader["legal_address"].ToString();
                            txtDirector.Text = reader["director_name"].ToString();
                            txtPhone.Text = reader["phone"].ToString();
                            txtEmail.Text = reader["email"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных партнера: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtCompanyName.Text))
            {
                MessageBox.Show("Введите наименование компании",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCompanyName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон компании",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Введите корректный email адрес",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    if (isEditMode)
                    {
                        // Обновление существующего партнера
                        string query = @"
                            UPDATE Партнеры 
                            SET company_name = @CompanyName,
                                partner_type = @PartnerType,
                                rating = @Rating,
                                legal_address = @Address,
                                director_name = @DirectorName,
                                phone = @Phone,
                                email = @Email
                            WHERE partner_id = @PartnerId";

                        SqlCommand command = new SqlCommand(query, connection);
                        SetCommandParameters(command);
                        command.Parameters.AddWithValue("@PartnerId", partnerId);

                        command.ExecuteNonQuery();
                    }
                    else
                    {
                        // Добавление нового партнера
                        string query = @"
                            INSERT INTO Партнеры 
                                (company_name, partner_type, rating, legal_address, director_name, phone, email)
                            VALUES 
                                (@CompanyName, @PartnerType, @Rating, @Address, @DirectorName, @Phone, @Email)";

                        SqlCommand command = new SqlCommand(query, connection);
                        SetCommandParameters(command);

                        command.ExecuteNonQuery();
                    }

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения партнера: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetCommandParameters(SqlCommand command)
        {
            command.Parameters.AddWithValue("@CompanyName", txtCompanyName.Text.Trim());
            command.Parameters.AddWithValue("@PartnerType", cmbPartnerType.SelectedItem.ToString());
            command.Parameters.AddWithValue("@Rating", (int)nudRating.Value);
            command.Parameters.AddWithValue("@Address",
                string.IsNullOrWhiteSpace(txtAddress.Text) ? DBNull.Value : (object)txtAddress.Text.Trim());
            command.Parameters.AddWithValue("@DirectorName",
                string.IsNullOrWhiteSpace(txtDirector.Text) ? DBNull.Value : (object)txtDirector.Text.Trim());
            command.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
            command.Parameters.AddWithValue("@Email",
                string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : (object)txtEmail.Text.Trim());
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем только цифры, пробел, +, -, (, )
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '+' && e.KeyChar != '-' && e.KeyChar != '(' && e.KeyChar != ')' && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }
    }
}