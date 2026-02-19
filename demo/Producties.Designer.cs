namespace demo
{
    partial class Producties
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PictureBox pbPhoto;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.Label lblProducer;
        private System.Windows.Forms.Label lblProvider;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblOldPrice;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pbPhoto = new PictureBox();
            lblTitle = new Label();
            lblDesc = new Label();
            lblProducer = new Label();
            lblProvider = new Label();
            lblUnit = new Label();
            lblStock = new Label();
            lblDiscount = new Label();
            lblPrice = new Label();
            lblOldPrice = new Label();
            ((System.ComponentModel.ISupportInitialize)pbPhoto).BeginInit();
            SuspendLayout();
            // 
            // pbPhoto
            // 
            pbPhoto.BackColor = Color.FromArgb(11, 24, 37);
            pbPhoto.BorderStyle = BorderStyle.FixedSingle;
            pbPhoto.Location = new Point(12, 12);
            pbPhoto.Name = "pbPhoto";
            pbPhoto.Size = new Size(170, 178);
            pbPhoto.TabIndex = 0;
            pbPhoto.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoEllipsis = true;
            lblTitle.Font = new Font("Bahnschrift SemiBold", 11F, FontStyle.Regular, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(224, 241, 255);
            lblTitle.Location = new Point(198, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(388, 26);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Категория товара | Наименование товара";
            // 
            // lblDesc
            // 
            lblDesc.AutoEllipsis = true;
            lblDesc.ForeColor = Color.FromArgb(153, 178, 201);
            lblDesc.Location = new Point(198, 40);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(388, 38);
            lblDesc.TabIndex = 2;
            lblDesc.Text = "Описание";
            // 
            // lblProducer
            // 
            lblProducer.AutoSize = false;
            lblProducer.ForeColor = Color.FromArgb(200, 228, 250);
            lblProducer.Location = new Point(198, 86);
            lblProducer.Name = "lblProducer";
            lblProducer.Size = new Size(388, 20);
            lblProducer.TabIndex = 3;
            lblProducer.Text = "Производитель:";
            // 
            // lblProvider
            // 
            lblProvider.AutoSize = false;
            lblProvider.ForeColor = Color.FromArgb(200, 228, 250);
            lblProvider.Location = new Point(198, 108);
            lblProvider.Name = "lblProvider";
            lblProvider.Size = new Size(388, 20);
            lblProvider.TabIndex = 4;
            lblProvider.Text = "Поставщик:";
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = false;
            lblUnit.ForeColor = Color.FromArgb(200, 228, 250);
            lblUnit.Location = new Point(198, 130);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(388, 20);
            lblUnit.TabIndex = 5;
            lblUnit.Text = "Ед. измерения:";
            // 
            // lblStock
            // 
            lblStock.AutoSize = false;
            lblStock.ForeColor = Color.FromArgb(200, 228, 250);
            lblStock.Location = new Point(198, 152);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(388, 20);
            lblStock.TabIndex = 6;
            lblStock.Text = "На складе:";
            // 
            // lblDiscount
            // 
            lblDiscount.AutoSize = true;
            lblDiscount.BackColor = Color.FromArgb(15, 190, 245);
            lblDiscount.Font = new Font("Bahnschrift SemiBold", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblDiscount.ForeColor = Color.FromArgb(8, 18, 31);
            lblDiscount.Location = new Point(596, 74);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Padding = new Padding(8, 3, 8, 3);
            lblDiscount.Size = new Size(54, 26);
            lblDiscount.TabIndex = 7;
            lblDiscount.Text = "10%";
            // 
            // lblPrice
            // 
            lblPrice.Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblPrice.ForeColor = Color.FromArgb(255, 176, 84);
            lblPrice.Location = new Point(596, 14);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(132, 24);
            lblPrice.TabIndex = 8;
            lblPrice.Text = "Цена:";
            // 
            // lblOldPrice
            // 
            lblOldPrice.ForeColor = Color.FromArgb(153, 178, 201);
            lblOldPrice.Location = new Point(596, 42);
            lblOldPrice.Name = "lblOldPrice";
            lblOldPrice.Size = new Size(120, 20);
            lblOldPrice.TabIndex = 9;
            lblOldPrice.Text = "0.00";
            lblOldPrice.Visible = false;
            // 
            // Producties
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 31, 47);
            BorderStyle = BorderStyle.FixedSingle;
            ForeColor = Color.FromArgb(230, 242, 255);
            Margin = new Padding(0, 0, 0, 14);
            Padding = new Padding(8);
            Controls.Add(lblOldPrice);
            Controls.Add(lblPrice);
            Controls.Add(lblDiscount);
            Controls.Add(lblStock);
            Controls.Add(lblUnit);
            Controls.Add(lblProvider);
            Controls.Add(lblProducer);
            Controls.Add(lblDesc);
            Controls.Add(lblTitle);
            Controls.Add(pbPhoto);
            Name = "Producties";
            Size = new Size(742, 205);
            Load += Producties_Load;
            ((System.ComponentModel.ISupportInitialize)pbPhoto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
