namespace PartnerSystem.Forms
{
    partial class SaleAddForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblTotal;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblProduct = new Label();
            lblQuantity = new Label();
            lblDate = new Label();
            lblPrice = new Label();
            lblTotal = new Label();
            cmbProduct = new ComboBox();
            nudQuantity = new NumericUpDown();
            dtpDate = new DateTimePicker();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(23, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(242, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Добавить продажу";
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Font = new Font("Segoe UI", 9F);
            lblProduct.Location = new Point(23, 80);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(92, 20);
            lblProduct.TabIndex = 19;
            lblProduct.Text = "Продукция*";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Segoe UI", 9F);
            lblQuantity.Location = new Point(23, 133);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(96, 20);
            lblQuantity.TabIndex = 18;
            lblQuantity.Text = "Количество*";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 9F);
            lblDate.Location = new Point(23, 187);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(108, 20);
            lblDate.TabIndex = 17;
            lblDate.Text = "Дата продажи";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 9F);
            lblPrice.Location = new Point(23, 240);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(114, 20);
            lblPrice.TabIndex = 13;
            lblPrice.Text = "Цена за ед.: 0 ₽";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.Location = new Point(23, 280);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(93, 23);
            lblTotal.TabIndex = 12;
            lblTotal.Text = "Итого: 0 ₽";
            // 
            // cmbProduct
            // 
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.Font = new Font("Segoe UI", 9F);
            cmbProduct.Location = new Point(206, 76);
            cmbProduct.Margin = new Padding(3, 4, 3, 4);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(342, 28);
            cmbProduct.TabIndex = 16;
            // 
            // nudQuantity
            // 
            nudQuantity.Font = new Font("Segoe UI", 9F);
            nudQuantity.Location = new Point(206, 129);
            nudQuantity.Margin = new Padding(3, 4, 3, 4);
            nudQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(137, 27);
            nudQuantity.TabIndex = 15;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dtpDate
            // 
            dtpDate.Font = new Font("Segoe UI", 9F);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(206, 183);
            dtpDate.Margin = new Padding(3, 4, 3, 4);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(228, 27);
            dtpDate.TabIndex = 14;
            dtpDate.Value = new DateTime(2026, 3, 18, 17, 33, 55, 583);
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(103, 186, 128);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(94, 333);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(114, 47);
            btnSave.TabIndex = 10;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(220, 53, 69);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(260, 333);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(114, 47);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // SaleAddForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 232, 211);
            ClientSize = new Size(552, 399);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblTotal);
            Controls.Add(lblPrice);
            Controls.Add(dtpDate);
            Controls.Add(nudQuantity);
            Controls.Add(cmbProduct);
            Controls.Add(lblDate);
            Controls.Add(lblQuantity);
            Controls.Add(lblProduct);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "SaleAddForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Продажа — Мастер Пол";
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}