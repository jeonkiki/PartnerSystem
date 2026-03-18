namespace PartnerSystem.Forms
{
    partial class SalesHistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPartnerName;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.Button btnAddSale;
        private System.Windows.Forms.Button btnDeleteSale;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblPartnerName = new Label();
            dgvHistory = new DataGridView();
            btnBack = new Button();
            btnAddSale = new Button();
            btnDeleteSale = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(23, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(215, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "История продаж";
            // 
            // lblPartnerName
            // 
            lblPartnerName.AutoSize = true;
            lblPartnerName.Font = new Font("Segoe UI", 11F);
            lblPartnerName.Location = new Point(23, 60);
            lblPartnerName.Name = "lblPartnerName";
            lblPartnerName.Size = new Size(0, 25);
            lblPartnerName.TabIndex = 1;
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.BackgroundColor = Color.White;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Control;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvHistory.DefaultCellStyle = dataGridViewCellStyle6;
            dgvHistory.Location = new Point(23, 107);
            dgvHistory.Margin = new Padding(3, 4, 3, 4);
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersWidth = 51;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(617, 373);
            dgvHistory.TabIndex = 2;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(103, 186, 128);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(274, 507);
            btnBack.Margin = new Padding(3, 4, 3, 4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(114, 47);
            btnBack.TabIndex = 3;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // btnAddSale
            // 
            btnAddSale.BackColor = Color.FromArgb(103, 186, 128);
            btnAddSale.FlatStyle = FlatStyle.Flat;
            btnAddSale.Font = new Font("Segoe UI", 10F);
            btnAddSale.ForeColor = Color.White;
            btnAddSale.Location = new Point(23, 514);
            btnAddSale.Margin = new Padding(3, 4, 3, 4);
            btnAddSale.Name = "btnAddSale";
            btnAddSale.Size = new Size(171, 32);
            btnAddSale.TabIndex = 4;
            btnAddSale.Text = "Добавить продажу";
            btnAddSale.UseVisualStyleBackColor = false;
            // 
            // btnDeleteSale
            // 
            btnDeleteSale.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteSale.FlatStyle = FlatStyle.Flat;
            btnDeleteSale.Font = new Font("Segoe UI", 10F);
            btnDeleteSale.ForeColor = Color.White;
            btnDeleteSale.Location = new Point(469, 514);
            btnDeleteSale.Margin = new Padding(3, 4, 3, 4);
            btnDeleteSale.Name = "btnDeleteSale";
            btnDeleteSale.Size = new Size(171, 32);
            btnDeleteSale.TabIndex = 5;
            btnDeleteSale.Text = "Удалить продажу";
            btnDeleteSale.UseVisualStyleBackColor = false;
            // 
            // SalesHistoryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 232, 211);
            ClientSize = new Size(663, 573);
            Controls.Add(btnDeleteSale);
            Controls.Add(btnBack);
            Controls.Add(dgvHistory);
            Controls.Add(lblPartnerName);
            Controls.Add(lblTitle);
            Controls.Add(btnAddSale);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "SalesHistoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "История — Мастер Пол";
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

    }
}