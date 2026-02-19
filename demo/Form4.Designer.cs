namespace demo
{
    partial class Form4
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader colId;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.ColumnHeader colAddr;
        private System.Windows.Forms.ColumnHeader colCreate;
        private System.Windows.Forms.ColumnHeader colDelivery;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            listView1 = new ListView();
            colId = new ColumnHeader();
            colStatus = new ColumnHeader();
            colAddr = new ColumnHeader();
            colCreate = new ColumnHeader();
            colDelivery = new ColumnHeader();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // listView1
            // 
            listView1.BackColor = Color.FromArgb(13, 30, 45);
            listView1.BorderStyle = BorderStyle.FixedSingle;
            listView1.Columns.AddRange(new ColumnHeader[] { colId, colStatus, colAddr, colCreate, colDelivery });
            listView1.ForeColor = Color.FromArgb(234, 243, 255);
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(12, 12);
            listView1.Name = "listView1";
            listView1.Size = new Size(760, 360);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // colId
            // 
            colId.Text = "ID";
            // 
            // colStatus
            // 
            colStatus.Text = "Статус";
            colStatus.Width = 120;
            // 
            // colAddr
            // 
            colAddr.Text = "Пункт выдачи";
            colAddr.Width = 280;
            // 
            // colCreate
            // 
            colCreate.Text = "Дата заказа";
            colCreate.Width = 120;
            // 
            // colDelivery
            // 
            colDelivery.Text = "Дата выдачи";
            colDelivery.Width = 120;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(15, 190, 245);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(98, 228, 255);
            btnAdd.FlatAppearance.BorderSize = 1;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Bahnschrift SemiBold", 10F);
            btnAdd.ForeColor = Color.FromArgb(10, 20, 32);
            btnAdd.Location = new Point(12, 385);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 35);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Добавить";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(15, 190, 245);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderColor = Color.FromArgb(98, 228, 255);
            btnEdit.FlatAppearance.BorderSize = 1;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Bahnschrift SemiBold", 10F);
            btnEdit.ForeColor = Color.FromArgb(10, 20, 32);
            btnEdit.Location = new Point(138, 385);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(120, 35);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Редактировать";
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(255, 132, 18);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(255, 178, 98);
            btnDelete.FlatAppearance.BorderSize = 1;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Bahnschrift SemiBold", 10F);
            btnDelete.ForeColor = Color.FromArgb(10, 20, 32);
            btnDelete.Location = new Point(264, 385);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 35);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Удалить";
            btnDelete.Click += btnDelete_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(18, 43, 65);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(71, 141, 189);
            btnBack.FlatAppearance.BorderSize = 1;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Bahnschrift SemiBold", 10F);
            btnBack.ForeColor = Color.FromArgb(210, 236, 255);
            btnBack.Location = new Point(652, 385);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(120, 35);
            btnBack.TabIndex = 4;
            btnBack.Text = "Назад";
            btnBack.Click += btnBack_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(6, 16, 26);
            ClientSize = new Size(784, 431);
            Controls.Add(listView1);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnBack);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form4";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Заказы";
            ResumeLayout(false);
        }
    }
}
