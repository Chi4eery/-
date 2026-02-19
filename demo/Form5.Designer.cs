namespace demo
{
    partial class Form5
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblArticle;
        private System.Windows.Forms.TextBox txtArticle;

        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;

        private System.Windows.Forms.Label lblPoint;
        private System.Windows.Forms.ComboBox cmbPoint;

        private System.Windows.Forms.Label lblOrderDate;
        private System.Windows.Forms.DateTimePicker dtpOrder;

        private System.Windows.Forms.Label lblDeliveryDate;
        private System.Windows.Forms.DateTimePicker dtpDelivery;

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblArticle = new Label();
            txtArticle = new TextBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblPoint = new Label();
            cmbPoint = new ComboBox();
            lblOrderDate = new Label();
            dtpOrder = new DateTimePicker();
            lblDeliveryDate = new Label();
            dtpDelivery = new DateTimePicker();
            btnSave = new Button();
            btnCancel = new Button();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // lblArticle
            // 
            lblArticle.AutoSize = true;
            lblArticle.ForeColor = Color.FromArgb(210, 236, 255);
            lblArticle.Location = new Point(12, 15);
            lblArticle.Name = "lblArticle";
            lblArticle.Size = new Size(53, 15);
            lblArticle.TabIndex = 0;
            lblArticle.Text = "Артикул товара";
            // 
            // txtArticle
            // 
            txtArticle.BackColor = Color.FromArgb(14, 30, 46);
            txtArticle.BorderStyle = BorderStyle.FixedSingle;
            txtArticle.ForeColor = Color.FromArgb(236, 245, 255);
            txtArticle.Location = new Point(12, 33);
            txtArticle.Name = "txtArticle";
            txtArticle.Size = new Size(360, 23);
            txtArticle.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.FromArgb(210, 236, 255);
            lblStatus.Location = new Point(12, 70);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(80, 15);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Статус заказа";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(12, 88);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(360, 23);
            cmbStatus.TabIndex = 3;
            cmbStatus.BackColor = Color.FromArgb(14, 30, 46);
            cmbStatus.ForeColor = Color.FromArgb(236, 245, 255);
            // 
            // lblPoint
            // 
            lblPoint.AutoSize = true;
            lblPoint.ForeColor = Color.FromArgb(210, 236, 255);
            lblPoint.Location = new Point(12, 125);
            lblPoint.Name = "lblPoint";
            lblPoint.Size = new Size(84, 15);
            lblPoint.TabIndex = 4;
            lblPoint.Text = "Пункт выдачи";
            // 
            // cmbPoint
            // 
            cmbPoint.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPoint.FlatStyle = FlatStyle.Flat;
            cmbPoint.FormattingEnabled = true;
            cmbPoint.Location = new Point(12, 143);
            cmbPoint.Name = "cmbPoint";
            cmbPoint.Size = new Size(360, 23);
            cmbPoint.TabIndex = 5;
            cmbPoint.BackColor = Color.FromArgb(14, 30, 46);
            cmbPoint.ForeColor = Color.FromArgb(236, 245, 255);
            // 
            // lblOrderDate
            // 
            lblOrderDate.AutoSize = true;
            lblOrderDate.ForeColor = Color.FromArgb(210, 236, 255);
            lblOrderDate.Location = new Point(12, 180);
            lblOrderDate.Name = "lblOrderDate";
            lblOrderDate.Size = new Size(69, 15);
            lblOrderDate.TabIndex = 6;
            lblOrderDate.Text = "Дата заказа";
            // 
            // dtpOrder
            // 
            dtpOrder.Location = new Point(12, 198);
            dtpOrder.Name = "dtpOrder";
            dtpOrder.Size = new Size(360, 23);
            dtpOrder.TabIndex = 7;
            dtpOrder.CalendarMonthBackground = Color.FromArgb(14, 30, 46);
            // 
            // lblDeliveryDate
            // 
            lblDeliveryDate.AutoSize = true;
            lblDeliveryDate.ForeColor = Color.FromArgb(210, 236, 255);
            lblDeliveryDate.Location = new Point(12, 235);
            lblDeliveryDate.Name = "lblDeliveryDate";
            lblDeliveryDate.Size = new Size(76, 15);
            lblDeliveryDate.TabIndex = 8;
            lblDeliveryDate.Text = "Дата выдачи";
            // 
            // dtpDelivery
            // 
            dtpDelivery.Location = new Point(12, 253);
            dtpDelivery.Name = "dtpDelivery";
            dtpDelivery.Size = new Size(360, 23);
            dtpDelivery.TabIndex = 9;
            dtpDelivery.CalendarMonthBackground = Color.FromArgb(14, 30, 46);
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(255, 132, 18);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(255, 178, 98);
            btnSave.FlatAppearance.BorderSize = 1;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Bahnschrift SemiBold", 10F);
            btnSave.ForeColor = Color.FromArgb(10, 20, 32);
            btnSave.Location = new Point(12, 300);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(115, 32);
            btnSave.TabIndex = 10;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(18, 43, 65);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(71, 141, 189);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Bahnschrift SemiBold", 10F);
            btnCancel.ForeColor = Color.FromArgb(210, 236, 255);
            btnCancel.Location = new Point(133, 300);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(115, 32);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(15, 190, 245);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(98, 228, 255);
            btnDelete.FlatAppearance.BorderSize = 1;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Bahnschrift SemiBold", 10F);
            btnDelete.ForeColor = Color.FromArgb(10, 20, 32);
            btnDelete.Location = new Point(257, 300);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(115, 32);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(6, 16, 26);
            ClientSize = new Size(388, 348);
            Controls.Add(btnDelete);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(dtpDelivery);
            Controls.Add(lblDeliveryDate);
            Controls.Add(dtpOrder);
            Controls.Add(lblOrderDate);
            Controls.Add(cmbPoint);
            Controls.Add(lblPoint);
            Controls.Add(cmbStatus);
            Controls.Add(lblStatus);
            Controls.Add(txtArticle);
            Controls.Add(lblArticle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form5";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Заказ";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
