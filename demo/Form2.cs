using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace demo
{
    public partial class Form2 : Form
    {
        private readonly string podkl =
            @"Data Source=localhost\SQLEXPRESS;Initial Catalog=SportsShopDB;Integrated Security=True;TrustServerCertificate=True";

        private readonly int _role;
        private readonly bool _advanced; // менеджер + админ
        private readonly bool _admin;    // только админ
        private readonly int? _currentUserId;

        private class ProviderItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public override string ToString() => Name;
        }

        public Form2(int role, string fio, int? currentUserId = null)
        {
            InitializeComponent();

            _role = role;
            _admin = (role == 1);
            _advanced = (role == 1 || role == 2); // 2 = менеджер
            _currentUserId = currentUserId;

            label1.Text = fio;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.WrapContents = false;
            flowLayoutPanel1.AutoScroll = true;

            // Права: кнопки только для Админа
            btnAdd.Visible = btnDelete.Visible = btnEdit.Visible = _admin;

            // По ТЗ: гость/клиент без поиска/сортировки/фильтрации
            txtSearch.Visible = cmbSort.Visible = cmbFilter.Visible = _advanced;

            // По ТЗ М4: кнопка "Заказы" видна менеджеру и админу
            btnOrders.Visible = _advanced;

            // стартовые значения
            cmbSort.SelectedIndex = 0;

            LoadProvidersToFilter();
            LoadProducts();
        }

        private void LoadProvidersToFilter()
        {
            if (!_advanced)
            {
                cmbFilter.Items.Clear();
                cmbFilter.Items.Add("Все поставщики");
                cmbFilter.SelectedIndex = 0;
                return;
            }

            cmbFilter.Items.Clear();
            cmbFilter.Items.Add(new ProviderItem { Id = 0, Name = "Все поставщики" });

            using (var c = new SqlConnection(podkl))
            {
                c.Open();
                using var cmd = new SqlCommand("SELECT Id, Name FROM dbo.Provider ORDER BY Name", c);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    cmbFilter.Items.Add(new ProviderItem
                    {
                        Id = Convert.ToInt32(r["Id"]),
                        Name = r["Name"].ToString()
                    });
                }
            }

            cmbFilter.SelectedIndex = 0;
        }

        public void LoadProducts()
        {
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.Tag = null;

            using (SqlConnection c = new SqlConnection(podkl))
            {
                try
                {
                    c.Open();

                    string sql = @"
SELECT 
    p.Id, p.Article, p.Name, p.[Description], p.Price, p.Discount, p.AmountInStock, p.Photo,
    pr.Name   AS ProducerName,
    prov.Name AS ProviderName,
    cat.Name  AS CategoryName,
    u.Name    AS UnitName
FROM dbo.Product p
LEFT JOIN dbo.Producer pr ON p.ProducerId = pr.Id
LEFT JOIN dbo.Provider prov ON p.ProviderId = prov.Id
LEFT JOIN dbo.Category cat ON p.CategoryId = cat.Id
LEFT JOIN dbo.Unit u ON p.UnitId = u.Id
";

                    string where = "";
                    if (_advanced)
                    {
                        int providerId = 0;
                        if (cmbFilter.SelectedItem is ProviderItem pi)
                            providerId = pi.Id;

                        where = @"
WHERE
(
    p.Name LIKE @s OR
    p.[Description] LIKE @s OR
    p.Article LIKE @s OR
    pr.Name LIKE @s OR
    prov.Name LIKE @s OR
    cat.Name LIKE @s OR
    u.Name LIKE @s
)
";

                        if (providerId != 0)
                            where += " AND p.ProviderId = @provId \n";
                    }

                    string orderBy = "";
                    if (_advanced)
                    {
                        if (cmbSort.SelectedIndex == 1) orderBy = " ORDER BY p.AmountInStock ASC";
                        if (cmbSort.SelectedIndex == 2) orderBy = " ORDER BY p.AmountInStock DESC";
                    }

                    sql = sql + where + orderBy;

                    using var cmd = new SqlCommand(sql, c);

                    if (_advanced)
                    {
                        cmd.Parameters.AddWithValue("@s", "%" + (txtSearch.Text ?? "") + "%");

                        int providerId = 0;
                        if (cmbFilter.SelectedItem is ProviderItem pi)
                            providerId = pi.Id;

                        if (providerId != 0)
                            cmd.Parameters.AddWithValue("@provId", providerId);
                    }

                    using var r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        var card = new Producties();

                        decimal price = Convert.ToDecimal(r["Price"]);
                        decimal discount = Convert.ToDecimal(r["Discount"]);
                        decimal stock = Convert.ToDecimal(r["AmountInStock"]);

                        card.FillData(
                            r["CategoryName"]?.ToString() ?? "",
                            r["Name"]?.ToString() ?? "",
                            r["Description"]?.ToString() ?? "",
                            r["ProducerName"]?.ToString() ?? "",
                            r["ProviderName"]?.ToString() ?? "",
                            price,
                            discount,
                            r["UnitName"]?.ToString() ?? "",
                            stock,
                            r["Photo"]?.ToString() ?? ""
                        );

                        card.Tag = Convert.ToInt32(r["Id"]);

                        // 1) клик = выделить
                        void selectCard(object s, EventArgs e)
                        {
                            foreach (Control ct in flowLayoutPanel1.Controls)
                            {
                                if (ct is Producties p)
                                {
                                    p.SetSelected(false);
                                }
                            }

                            card.SetSelected(true);
                            flowLayoutPanel1.Tag = card.Tag;
                        }

                        // 2) двойной клик = редактировать (ТОЛЬКО для админа)
                        void editCard(object s, EventArgs e)
                        {
                            if (_admin)
                                OpenEdit((int)card.Tag);
                        }

                        WireClicks(card, selectCard, editCard);

                        flowLayoutPanel1.Controls.Add(card);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void WireClicks(Control root, EventHandler onClick, EventHandler onDoubleClick)
        {
            root.Click += onClick;
            root.DoubleClick += onDoubleClick;

            foreach (Control ch in root.Controls)
                WireClicks(ch, onClick, onDoubleClick);
        }

        // По ТЗ: не более 1 окна редактирования
        private void OpenEdit(int? id)
        {
            if (Application.OpenForms["Form3"] != null) return;

            Form3 f = new Form3(id);
            f.Owner = this;
            if (f.ShowDialog() == DialogResult.OK)
                LoadProducts();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (flowLayoutPanel1.Tag != null)
                OpenEdit((int)flowLayoutPanel1.Tag);
            else
                MessageBox.Show("Сначала выберите товар, кликнув по нему!",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnAdd_Click(object sender, EventArgs e) => OpenEdit(null);

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!_admin) return;

            if (flowLayoutPanel1.Tag == null)
            {
                MessageBox.Show("Сначала выберите товар!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)flowLayoutPanel1.Tag;

            if (MessageBox.Show("Удалить выбранный товар? Это действие нельзя отменить.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            using (var c = new SqlConnection(podkl))
            {
                c.Open();

                // По ТЗ: если товар в заказе — удалять нельзя
                using (var check = new SqlCommand("SELECT COUNT(*) FROM dbo.ProductInOrder WHERE ProductId=@id", c))
                {
                    check.Parameters.AddWithValue("@id", id);
                    int cnt = Convert.ToInt32(check.ExecuteScalar());
                    if (cnt > 0)
                    {
                        MessageBox.Show("Нельзя удалить товар: он присутствует в заказе.",
                            "Запрещено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                using (var del = new SqlCommand("DELETE FROM dbo.Product WHERE Id=@id", c))
                {
                    del.Parameters.AddWithValue("@id", id);
                    del.ExecuteNonQuery();
                }
            }

            LoadProducts();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            Close();
        }

        // Кнопка "Заказы" (М4)
        private void btnOrders_Click(object sender, EventArgs e)
        {
            if (!_advanced) return;

            // если у тебя будет Form4 в namespace demo
            if (Application.OpenForms["Form4"] != null) return;

            Form4 f4 = new Form4(_role, _currentUserId);
            f4.Owner = this;
            f4.ShowDialog();
        }

        // Реальное время (по ТЗ)
        private void txtSearch_TextChanged(object sender, EventArgs e) { if (_advanced) LoadProducts(); }
        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) { if (_advanced) LoadProducts(); }
        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e) { if (_advanced) LoadProducts(); }

        private void Form2_Load(object sender, EventArgs e) { }
    }
}
