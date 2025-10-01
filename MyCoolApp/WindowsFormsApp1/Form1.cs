using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PartnerManagementSystem
{
    public partial class MainForm : Form
    {
        private string connectionString = @"Data Source=WIN-E35DNA7AABF\SQLEXPRESS;Initial Catalog=УП;Integrated Security=True";
        private string userRole;
        private int userId;
        private string userName;

        public MainForm(string role, int userId, string userName)
        {
            this.userRole = role;
            this.userId = userId;
            this.userName = userName;
            
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ApplyRoleRestrictions();
            LoadPartners();
            ApplyStyles();
            LoadLogo();
        }

        private void LoadLogo()
        {
            try
            {
                // Попробуем загрузить логотип из разных мест
                string logoPath = System.IO.Path.Combine(Application.StartupPath, "logo.png");
                if (System.IO.File.Exists(logoPath))
                {
                    logoPictureBox.Image = Image.FromFile(logoPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки логотипа: {ex.Message}");
            }
        }

        private void ApplyRoleRestrictions()
        {
            // Устанавливаем заголовок с ролью пользователя
            this.Text = $"Система управления партнерами - {userName} ({userRole})";
            lblUserInfo.Text = $"{userName} ({userRole})";

            // Разграничение прав в зависимости от роли
            switch (userRole)
            {
                case "Партнер":
                    btnAddPartner.Visible = false;
                    btnEditPartner.Visible = false;
                    btnDeletePartner.Visible = false;
                    btnCalculateMaterials.Visible = false;
                    lblTitle.Text = "Мои партнеры";
                    break;

                case "Менеджер":
                    btnDeletePartner.Visible = false;
                    break;

                case "Администратор":
                    // Все кнопки доступны
                    break;
            }
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9);

            headerPanel.BackColor = Color.White;
            contentPanel.BackColor = Color.White;
            footerPanel.BackColor = Color.White;

            lblTitle.ForeColor = Color.FromArgb(103, 186, 128);
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            lblUserInfo.ForeColor = Color.FromArgb(103, 186, 128);
            lblUserInfo.Font = new Font("Segoe UI", 9, FontStyle.Italic);

            dataGridViewPartners.BackgroundColor = Color.White;
            dataGridViewPartners.GridColor = Color.LightGray;
            dataGridViewPartners.DefaultCellStyle.BackColor = Color.White;
            dataGridViewPartners.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dataGridViewPartners.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(244, 232, 211);

            StyleButton(btnShowSalesHistory);
            StyleButton(btnCalculateMaterials);
            StyleButton(btnAddPartner);
            StyleButton(btnEditPartner);
            StyleButton(btnDeletePartner);
            StyleButton(btnLogout);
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

        private void LoadPartners()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT 
                            partner_id,
                            company_name as 'Название компании',
                            partner_type as 'Тип партнера',
                            rating as 'Рейтинг',
                            phone as 'Телефон',
                            email as 'Email'
                        FROM Партнеры 
                        ORDER BY company_name";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridViewPartners.DataSource = table;
                    FormatDataGridView();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнеров: {ex.Message}");
            }
        }

        private void FormatDataGridView()
        {
            dataGridViewPartners.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPartners.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPartners.ReadOnly = true;
            dataGridViewPartners.RowHeadersVisible = false;

            dataGridViewPartners.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(103, 186, 128);
            dataGridViewPartners.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewPartners.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dataGridViewPartners.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            if (dataGridViewPartners.Columns["partner_id"] != null)
                dataGridViewPartners.Columns["partner_id"].Visible = false;
        }

        private void btnShowSalesHistory_Click(object sender, EventArgs e)
        {
            if (!IsValidRowSelected())
            {
                MessageBox.Show("Выберите партнера для просмотра истории продаж",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int partnerId = GetSelectedPartnerId();
            string partnerName = dataGridViewPartners.SelectedRows[0].Cells["Название компании"].Value.ToString();

            SalesHistoryForm historyForm = new SalesHistoryForm(partnerId, partnerName);
            historyForm.ShowDialog();
        }

        private void btnCalculateMaterials_Click(object sender, EventArgs e)
        {
            if (userRole == "Партнер")
            {
                MessageBox.Show("У вас нет прав доступа к калькулятору материалов",
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MaterialsCalculatorForm calculatorForm = new MaterialsCalculatorForm();
            calculatorForm.ShowDialog();
        }


        private void btnAddPartner_Click(object sender, EventArgs e)
        {
            if (userRole != "Администратор" && userRole != "Менеджер")
            {
                MessageBox.Show("У вас нет прав для добавления партнеров",
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            PartnerEditForm editForm = new PartnerEditForm();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadPartners();
            }
        }

        private void btnEditPartner_Click(object sender, EventArgs e)
        {
            if (!IsValidRowSelected())
            {
                MessageBox.Show("Выберите партнера для редактирования",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (userRole != "Администратор" && userRole != "Менеджер")
            {
                MessageBox.Show("У вас нет прав для редактирования партнеров",
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int partnerId = GetSelectedPartnerId();

            // УБИРАЕМ userRole из конструктора если его нет
            PartnerEditForm editForm = new PartnerEditForm(partnerId);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadPartners();
            }
        }
        private void btnDeletePartner_Click(object sender, EventArgs e)
        {
            if (!IsValidRowSelected())
            {
                MessageBox.Show("Выберите партнера для удаления",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (userRole != "Администратор")
            {
                MessageBox.Show("Только администратор может удалять партнеров",
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int partnerId = GetSelectedPartnerId();
            string partnerName = dataGridViewPartners.SelectedRows[0].Cells["Название компании"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить партнера '{partnerName}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DeletePartner(partnerId);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти из системы?",
                "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private bool IsValidRowSelected()
        {
            return dataGridViewPartners.SelectedRows.Count > 0 &&
                   !dataGridViewPartners.SelectedRows[0].IsNewRow &&
                   dataGridViewPartners.SelectedRows[0].Cells["partner_id"].Value != null;
        }

        private int GetSelectedPartnerId()
        {
            return Convert.ToInt32(dataGridViewPartners.SelectedRows[0].Cells["partner_id"].Value);
        }

        private void DeletePartner(int partnerId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM Партнеры WHERE partner_id = @PartnerId";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@PartnerId", partnerId);
                    command.ExecuteNonQuery();

                    LoadPartners();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления партнера: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewPartners_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dataGridViewPartners.Rows[e.RowIndex].IsNewRow)
            {
                btnEditPartner_Click(sender, e);
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти из системы?",
                    "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}