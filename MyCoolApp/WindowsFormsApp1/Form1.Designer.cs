using System.Windows.Forms;

namespace PartnerManagementSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dataGridViewPartners;
        private Button btnShowSalesHistory;
        private Button btnCalculateMaterials;
        private Button btnAddPartner;
        private Button btnEditPartner;
        private Button btnDeletePartner;
        private Button btnLogout;
        private Label lblTitle;
        private Label lblUserInfo;
        private PictureBox logoPictureBox;
        private Panel headerPanel;
        private Panel contentPanel;
        private Panel footerPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.lblTitle = new System.Windows.Forms.Label();
            this.dataGridViewPartners = new System.Windows.Forms.DataGridView();
            this.btnShowSalesHistory = new System.Windows.Forms.Button();
            this.btnCalculateMaterials = new System.Windows.Forms.Button();
            this.btnAddPartner = new System.Windows.Forms.Button();
            this.btnEditPartner = new System.Windows.Forms.Button();
            this.btnDeletePartner = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.footerPanel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPartners)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.headerPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.footerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(80, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(306, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Управление партнерами";
            // 
            // dataGridViewPartners
            // 
            this.dataGridViewPartners.AllowUserToAddRows = false;
            this.dataGridViewPartners.AllowUserToDeleteRows = false;
            this.dataGridViewPartners.AllowUserToResizeColumns = false;
            this.dataGridViewPartners.AllowUserToResizeRows = false;
            this.dataGridViewPartners.ColumnHeadersHeight = 29;
            this.dataGridViewPartners.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewPartners.Location = new System.Drawing.Point(10, 10);
            this.dataGridViewPartners.Name = "dataGridViewPartners";
            this.dataGridViewPartners.RowHeadersWidth = 51;
            this.dataGridViewPartners.Size = new System.Drawing.Size(764, 350);
            this.dataGridViewPartners.TabIndex = 1;
            this.dataGridViewPartners.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewPartners_CellDoubleClick);
            // 
            // btnShowSalesHistory
            // 
            this.btnShowSalesHistory.Location = new System.Drawing.Point(300, 10);
            this.btnShowSalesHistory.Name = "btnShowSalesHistory";
            this.btnShowSalesHistory.Size = new System.Drawing.Size(140, 35);
            this.btnShowSalesHistory.TabIndex = 2;
            this.btnShowSalesHistory.Text = "История продаж";
            this.btnShowSalesHistory.UseVisualStyleBackColor = false;
            this.btnShowSalesHistory.Click += new System.EventHandler(this.btnShowSalesHistory_Click);
            // 
            // btnCalculateMaterials
            // 
            this.btnCalculateMaterials.Location = new System.Drawing.Point(450, 10);
            this.btnCalculateMaterials.Name = "btnCalculateMaterials";
            this.btnCalculateMaterials.Size = new System.Drawing.Size(140, 35);
            this.btnCalculateMaterials.TabIndex = 3;
            this.btnCalculateMaterials.Text = "Калькулятор";
            this.btnCalculateMaterials.UseVisualStyleBackColor = false;
            this.btnCalculateMaterials.Click += new System.EventHandler(this.btnCalculateMaterials_Click);
            // 
            // btnAddPartner
            // 
            this.btnAddPartner.Location = new System.Drawing.Point(10, 10);
            this.btnAddPartner.Name = "btnAddPartner";
            this.btnAddPartner.Size = new System.Drawing.Size(90, 35);
            this.btnAddPartner.TabIndex = 4;
            this.btnAddPartner.Text = "Добавить";
            this.btnAddPartner.UseVisualStyleBackColor = false;
            this.btnAddPartner.Click += new System.EventHandler(this.btnAddPartner_Click);
            // 
            // btnEditPartner
            // 
            this.btnEditPartner.Location = new System.Drawing.Point(110, 10);
            this.btnEditPartner.Name = "btnEditPartner";
            this.btnEditPartner.Size = new System.Drawing.Size(90, 35);
            this.btnEditPartner.TabIndex = 5;
            this.btnEditPartner.Text = "Изменить";
            this.btnEditPartner.UseVisualStyleBackColor = false;
            this.btnEditPartner.Click += new System.EventHandler(this.btnEditPartner_Click);
            // 
            // btnDeletePartner
            // 
            this.btnDeletePartner.Location = new System.Drawing.Point(210, 10);
            this.btnDeletePartner.Name = "btnDeletePartner";
            this.btnDeletePartner.Size = new System.Drawing.Size(80, 35);
            this.btnDeletePartner.TabIndex = 6;
            this.btnDeletePartner.Text = "Удалить";
            this.btnDeletePartner.UseVisualStyleBackColor = false;
            this.btnDeletePartner.Click += new System.EventHandler(this.btnDeletePartner_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.Location = new System.Drawing.Point(650, 10);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(90, 35);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "Выйти";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserInfo.AutoSize = true;
            this.lblUserInfo.Location = new System.Drawing.Point(450, 20);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(117, 16);
            this.lblUserInfo.TabIndex = 8;
            this.lblUserInfo.Text = "Пользователь: ...";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // logoPictureBox
            // 
            this.logoPictureBox.Image = global::WindowsFormsApp1.Properties.Resources.logo;
            this.logoPictureBox.Location = new System.Drawing.Point(15, 10);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new System.Drawing.Size(50, 30);
            this.logoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoPictureBox.TabIndex = 9;
            this.logoPictureBox.TabStop = false;
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.White;
            this.headerPanel.Controls.Add(this.lblUserInfo);
            this.headerPanel.Controls.Add(this.logoPictureBox);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(784, 50);
            this.headerPanel.TabIndex = 10;
            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.White;
            this.contentPanel.Controls.Add(this.dataGridViewPartners);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 50);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(10);
            this.contentPanel.Size = new System.Drawing.Size(784, 370);
            this.contentPanel.TabIndex = 11;
            // 
            // footerPanel
            // 
            this.footerPanel.BackColor = System.Drawing.Color.White;
            this.footerPanel.Controls.Add(this.btnLogout);
            this.footerPanel.Controls.Add(this.btnAddPartner);
            this.footerPanel.Controls.Add(this.btnDeletePartner);
            this.footerPanel.Controls.Add(this.btnEditPartner);
            this.footerPanel.Controls.Add(this.btnCalculateMaterials);
            this.footerPanel.Controls.Add(this.btnShowSalesHistory);
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Location = new System.Drawing.Point(0, 420);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Size = new System.Drawing.Size(784, 61);
            this.footerPanel.TabIndex = 12;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(784, 481);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.footerPanel);
            this.Controls.Add(this.headerPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(800, 520);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Система управления партнерами";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPartners)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.footerPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}