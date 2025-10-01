using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace PartnerManagementSystem
{
    public partial class SalesHistoryForm : Form
    {
        private string connectionString = @"Data Source=WIN-E35DNA7AABF\SQLEXPRESS;Initial Catalog=УП;Integrated Security=True";
        private int partnerId;
        private string partnerName;

        public SalesHistoryForm(int partnerId, string partnerName)
        {
            InitializeComponent();
            this.partnerId = partnerId;
            this.partnerName = partnerName;
            InitializeForm();
            LoadSalesHistory();
        }

        private void InitializeForm()
        {
            this.Text = $"История продаж - {partnerName}";
            this.BackColor = Color.White; // #FFFFFF
            this.Font = new Font("Segoe UI", 9);

            // Стилизация заголовка
            lblTitle.Text = $"История реализации продукции для: {partnerName}";
            lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(103, 186, 128); // #67BA80

            // Стилизация кнопки экспорта
            btnExport.BackColor = Color.FromArgb(103, 186, 128); // #67BA80
            btnExport.ForeColor = Color.White;
            btnExport.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.FlatAppearance.BorderSize = 0;
        }

        private void LoadSalesHistory()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                SELECT 
                    p.product_name as Наименование,
                    hs.quantity as Количество,
                    hs.sale_date as ДатаПродажи,
                    hs.sale_amount as Сумма,
                    e.full_name as Менеджер
                FROM ИсторияПродаж hs
                INNER JOIN Продукция p ON hs.product_id = p.product_id
                INNER JOIN Сотрудники e ON hs.manager_id = e.employee_id
                WHERE hs.partner_id = @PartnerId
                ORDER BY hs.sale_date DESC";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@PartnerId", partnerId);


                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridViewSales.DataSource = table;
                    FormatSalesDataGridView();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории продаж: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatSalesDataGridView()
        {
            dataGridViewSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewSales.ReadOnly = true;
            dataGridViewSales.RowHeadersVisible = false;

            // Основной стиль
            dataGridViewSales.BackgroundColor = Color.White;
            dataGridViewSales.DefaultCellStyle.BackColor = Color.White;
            dataGridViewSales.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dataGridViewSales.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(244, 232, 211); // #F4E8D3

            // Стиль заголовков
            dataGridViewSales.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(103, 186, 128); // #67BA80
            dataGridViewSales.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewSales.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dataGridViewSales.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            if (dataGridViewSales.Columns["ДатаПродажи"] != null)
            {
                dataGridViewSales.Columns["ДатаПродажи"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dataGridViewSales.Columns["ДатаПродажи"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dataGridViewSales.Columns["Сумма"] != null)
            {
                dataGridViewSales.Columns["Сумма"].DefaultCellStyle.Format = "N2";
                dataGridViewSales.Columns["Сумма"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dataGridViewSales.Columns["Количество"] != null)
            {
                dataGridViewSales.Columns["Количество"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportToExcel();
        }

        private void ExportToExcel()
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV файлы (*.csv)|*.csv";
                saveFileDialog.FileName = $"История_продаж_{partnerName}_{DateTime.Now:yyyyMMdd}.csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;

                    // Получаем данные из DataGridView
                    DataTable dataTable = (DataTable)dataGridViewSales.DataSource;

                    if (dataTable == null || dataTable.Rows.Count == 0)
                    {
                        MessageBox.Show("Нет данных для экспорта",
                            "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Создаем CSV файл
                    using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
                    {
                        // Записываем заголовки столбцов
                        string[] headers = new string[dataTable.Columns.Count];
                        for (int i = 0; i < dataTable.Columns.Count; i++)
                        {
                            headers[i] = EscapeCsvValue(dataTable.Columns[i].ColumnName);
                        }
                        writer.WriteLine(string.Join(";", headers));

                        // Записываем данные
                        foreach (DataRow row in dataTable.Rows)
                        {
                            string[] fields = new string[dataTable.Columns.Count];
                            for (int i = 0; i < dataTable.Columns.Count; i++)
                            {
                                fields[i] = EscapeCsvValue(row[i]?.ToString() ?? "");
                            }
                            writer.WriteLine(string.Join(";", fields));
                        }
                    }

                    MessageBox.Show($"Данные успешно экспортированы в файл:\n{filePath}",
                        "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Метод для экранирования значений CSV
        private string EscapeCsvValue(string value)
        {
            if (string.IsNullOrEmpty(value))
                return "";

            // Если значение содержит точку с запятой, кавычки или переносы строк - обрамляем в кавычки
            if (value.Contains(";") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
            {
                value = value.Replace("\"", "\"\""); // Экранируем кавычки
                value = $"\"{value}\""; // Обрамляем в кавычки
            }
            return value;
        }
    }
}