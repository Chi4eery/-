namespace demo
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblProducer;
        private System.Windows.Forms.Label lblProvider;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblDiscount;

        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.TextBox txtDiscount;

        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.ComboBox cmbProducer;
        private System.Windows.Forms.ComboBox cmbProvider;
        private System.Windows.Forms.ComboBox cmbUnit;

        private System.Windows.Forms.PictureBox pbPhoto;
        private System.Windows.Forms.Button btnSelectPhoto;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            lblDesc = new System.Windows.Forms.Label();
            lblCategory = new System.Windows.Forms.Label();
            lblProducer = new System.Windows.Forms.Label();
            lblProvider = new System.Windows.Forms.Label();
            lblUnit = new System.Windows.Forms.Label();
            lblPrice = new System.Windows.Forms.Label();
            lblStock = new System.Windows.Forms.Label();
            lblDiscount = new System.Windows.Forms.Label();

            txtTitle = new System.Windows.Forms.TextBox();
            txtDescription = new System.Windows.Forms.TextBox();
            txtPrice = new System.Windows.Forms.TextBox();
            txtStock = new System.Windows.Forms.TextBox();
            txtDiscount = new System.Windows.Forms.TextBox();

            cmbCategory = new System.Windows.Forms.ComboBox();
            cmbProducer = new System.Windows.Forms.ComboBox();
            cmbProvider = new System.Windows.Forms.ComboBox();
            cmbUnit = new System.Windows.Forms.ComboBox();

            pbPhoto = new System.Windows.Forms.PictureBox();
            btnSelectPhoto = new System.Windows.Forms.Button();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(pbPhoto)).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Bahnschrift SemiBold", 11F);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(210, 236, 255);
            lblTitle.Location = new System.Drawing.Point(18, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(59, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Название";

            // txtTitle
            txtTitle.Location = new System.Drawing.Point(18, 33);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new System.Drawing.Size(250, 23);
            txtTitle.TabIndex = 1;
            txtTitle.TextChanged += txtTitle_TextChanged;
            txtTitle.BackColor = System.Drawing.Color.FromArgb(14, 30, 46);
            txtTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtTitle.ForeColor = System.Drawing.Color.FromArgb(236, 245, 255);

            // lblDesc
            lblDesc.AutoSize = true;
            lblDesc.ForeColor = System.Drawing.Color.FromArgb(210, 236, 255);
            lblDesc.Location = new System.Drawing.Point(18, 65);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new System.Drawing.Size(62, 15);
            lblDesc.TabIndex = 2;
            lblDesc.Text = "Описание";

            // txtDescription
            txtDescription.Location = new System.Drawing.Point(18, 83);
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new System.Drawing.Size(250, 60);
            txtDescription.TabIndex = 3;
            txtDescription.BackColor = System.Drawing.Color.FromArgb(14, 30, 46);
            txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtDescription.ForeColor = System.Drawing.Color.FromArgb(236, 245, 255);

            // lblCategory
            lblCategory.AutoSize = true;
            lblCategory.ForeColor = System.Drawing.Color.FromArgb(210, 236, 255);
            lblCategory.Location = new System.Drawing.Point(18, 155);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new System.Drawing.Size(70, 15);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Категория";

            // cmbCategory
            cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbCategory.Location = new System.Drawing.Point(18, 173);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new System.Drawing.Size(250, 23);
            cmbCategory.TabIndex = 5;
            cmbCategory.BackColor = System.Drawing.Color.FromArgb(14, 30, 46);
            cmbCategory.ForeColor = System.Drawing.Color.FromArgb(236, 245, 255);

            // lblProducer
            lblProducer.AutoSize = true;
            lblProducer.ForeColor = System.Drawing.Color.FromArgb(210, 236, 255);
            lblProducer.Location = new System.Drawing.Point(18, 205);
            lblProducer.Name = "lblProducer";
            lblProducer.Size = new System.Drawing.Size(94, 15);
            lblProducer.TabIndex = 6;
            lblProducer.Text = "Производитель";

            // cmbProducer
            cmbProducer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbProducer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbProducer.Location = new System.Drawing.Point(18, 223);
            cmbProducer.Name = "cmbProducer";
            cmbProducer.Size = new System.Drawing.Size(250, 23);
            cmbProducer.TabIndex = 7;
            cmbProducer.BackColor = System.Drawing.Color.FromArgb(14, 30, 46);
            cmbProducer.ForeColor = System.Drawing.Color.FromArgb(236, 245, 255);

            // lblProvider
            lblProvider.AutoSize = true;
            lblProvider.ForeColor = System.Drawing.Color.FromArgb(210, 236, 255);
            lblProvider.Location = new System.Drawing.Point(18, 255);
            lblProvider.Name = "lblProvider";
            lblProvider.Size = new System.Drawing.Size(68, 15);
            lblProvider.TabIndex = 8;
            lblProvider.Text = "Поставщик";

            // cmbProvider
            cmbProvider.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbProvider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbProvider.Location = new System.Drawing.Point(18, 273);
            cmbProvider.Name = "cmbProvider";
            cmbProvider.Size = new System.Drawing.Size(250, 23);
            cmbProvider.TabIndex = 9;
            cmbProvider.BackColor = System.Drawing.Color.FromArgb(14, 30, 46);
            cmbProvider.ForeColor = System.Drawing.Color.FromArgb(236, 245, 255);

            // lblUnit
            lblUnit.AutoSize = true;
            lblUnit.ForeColor = System.Drawing.Color.FromArgb(210, 236, 255);
            lblUnit.Location = new System.Drawing.Point(18, 305);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new System.Drawing.Size(109, 15);
            lblUnit.TabIndex = 10;
            lblUnit.Text = "Ед. измерения";

            // cmbUnit
            cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbUnit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbUnit.Location = new System.Drawing.Point(18, 323);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Size = new System.Drawing.Size(250, 23);
            cmbUnit.TabIndex = 11;
            cmbUnit.BackColor = System.Drawing.Color.FromArgb(14, 30, 46);
            cmbUnit.ForeColor = System.Drawing.Color.FromArgb(236, 245, 255);

            // lblPrice
            lblPrice.AutoSize = true;
            lblPrice.ForeColor = System.Drawing.Color.FromArgb(255, 181, 93);
            lblPrice.Location = new System.Drawing.Point(298, 15);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new System.Drawing.Size(35, 15);
            lblPrice.TabIndex = 12;
            lblPrice.Text = "Цена";

            // txtPrice
            txtPrice.Location = new System.Drawing.Point(298, 33);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new System.Drawing.Size(150, 23);
            txtPrice.TabIndex = 13;
            txtPrice.BackColor = System.Drawing.Color.FromArgb(14, 30, 46);
            txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPrice.ForeColor = System.Drawing.Color.FromArgb(236, 245, 255);

            // lblStock
            lblStock.AutoSize = true;
            lblStock.ForeColor = System.Drawing.Color.FromArgb(210, 236, 255);
            lblStock.Location = new System.Drawing.Point(298, 65);
            lblStock.Name = "lblStock";
            lblStock.Size = new System.Drawing.Size(72, 15);
            lblStock.TabIndex = 14;
            lblStock.Text = "Количество";

            // txtStock
            txtStock.Location = new System.Drawing.Point(298, 83);
            txtStock.Name = "txtStock";
            txtStock.Size = new System.Drawing.Size(150, 23);
            txtStock.TabIndex = 15;
            txtStock.BackColor = System.Drawing.Color.FromArgb(14, 30, 46);
            txtStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtStock.ForeColor = System.Drawing.Color.FromArgb(236, 245, 255);

            // lblDiscount
            lblDiscount.AutoSize = true;
            lblDiscount.ForeColor = System.Drawing.Color.FromArgb(36, 210, 255);
            lblDiscount.Location = new System.Drawing.Point(298, 115);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new System.Drawing.Size(46, 15);
            lblDiscount.TabIndex = 16;
            lblDiscount.Text = "Скидка";

            // txtDiscount
            txtDiscount.Location = new System.Drawing.Point(298, 133);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.Size = new System.Drawing.Size(150, 23);
            txtDiscount.TabIndex = 17;
            txtDiscount.BackColor = System.Drawing.Color.FromArgb(14, 30, 46);
            txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtDiscount.ForeColor = System.Drawing.Color.FromArgb(236, 245, 255);

            // pbPhoto
            pbPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pbPhoto.BackColor = System.Drawing.Color.FromArgb(12, 24, 37);
            pbPhoto.Location = new System.Drawing.Point(474, 33);
            pbPhoto.Name = "pbPhoto";
            pbPhoto.Size = new System.Drawing.Size(181, 113);
            pbPhoto.TabIndex = 18;
            pbPhoto.TabStop = false;

            // btnSelectPhoto
            btnSelectPhoto.BackColor = System.Drawing.Color.FromArgb(14, 188, 244);
            btnSelectPhoto.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSelectPhoto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(101, 230, 255);
            btnSelectPhoto.FlatAppearance.BorderSize = 1;
            btnSelectPhoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSelectPhoto.Font = new System.Drawing.Font("Bahnschrift SemiBold", 10F);
            btnSelectPhoto.ForeColor = System.Drawing.Color.FromArgb(10, 20, 32);
            btnSelectPhoto.Location = new System.Drawing.Point(474, 152);
            btnSelectPhoto.Name = "btnSelectPhoto";
            btnSelectPhoto.Size = new System.Drawing.Size(181, 32);
            btnSelectPhoto.TabIndex = 19;
            btnSelectPhoto.Text = "Выбрать фото";
            btnSelectPhoto.UseVisualStyleBackColor = false;
            btnSelectPhoto.Click += btnSelectPhoto_Click;

            // btnSave
            btnSave.BackColor = System.Drawing.Color.FromArgb(255, 132, 18);
            btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(255, 178, 98);
            btnSave.FlatAppearance.BorderSize = 1;
            btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSave.Font = new System.Drawing.Font("Bahnschrift SemiBold", 10F);
            btnSave.ForeColor = System.Drawing.Color.FromArgb(10, 20, 32);
            btnSave.Location = new System.Drawing.Point(474, 205);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(181, 32);
            btnSave.TabIndex = 20;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            // btnCancel
            btnCancel.BackColor = System.Drawing.Color.FromArgb(18, 43, 65);
            btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(71, 141, 189);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancel.Font = new System.Drawing.Font("Bahnschrift SemiBold", 10F);
            btnCancel.ForeColor = System.Drawing.Color.FromArgb(210, 236, 255);
            btnCancel.Location = new System.Drawing.Point(474, 243);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(181, 32);
            btnCancel.TabIndex = 21;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            // Form3
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(6, 16, 26);
            ClientSize = new System.Drawing.Size(680, 370);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(btnSelectPhoto);
            Controls.Add(pbPhoto);
            Controls.Add(txtDiscount);
            Controls.Add(lblDiscount);
            Controls.Add(txtStock);
            Controls.Add(lblStock);
            Controls.Add(txtPrice);
            Controls.Add(lblPrice);
            Controls.Add(cmbUnit);
            Controls.Add(lblUnit);
            Controls.Add(cmbProvider);
            Controls.Add(lblProvider);
            Controls.Add(cmbProducer);
            Controls.Add(lblProducer);
            Controls.Add(cmbCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtDescription);
            Controls.Add(lblDesc);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);

            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form3";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Товар";
            Load += Form3_Load;

            ((System.ComponentModel.ISupportInitialize)(pbPhoto)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
