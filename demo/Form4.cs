using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace demo
{
    public partial class Form4 : Form
    {
        private readonly string _cn =
            @"Data Source=localhost\SQLEXPRESS;Initial Catalog=SportsShopDB;Integrated Security=True;TrustServerCertificate=True";

        private readonly int _role;
        private readonly bool _admin;
        private readonly int? _currentUserId;

        public Form4(int role, int? currentUserId)
        {
            InitializeComponent();
            _role = role;
            _admin = (role == 1);
            _currentUserId = currentUserId;

            btnAdd.Visible = _admin;
            btnDelete.Visible = _admin;

            LoadOrders();
        }

        private void LoadOrders()
        {
            listView1.Items.Clear();

            using (SqlConnection conn = new SqlConnection(_cn))
            {
                try
                {
                    conn.Open();

                    string sql = @"
SELECT 
    o.Id,
    os.Name AS StatusName,
    (ISNULL(LTRIM(RTRIM(p.City)), '') + ', ' + ISNULL(LTRIM(RTRIM(p.Street)), '')) AS FullAddr,
    o.CreationDate,
    o.DeliveryDate
FROM dbo.[Order] o
JOIN dbo.OrderStatus os ON o.StatusId = os.Id
JOIN dbo.PickUpPoint p ON o.PickUpPointId = p.Id
ORDER BY o.Id DESC;
";

                    using SqlCommand cmd = new SqlCommand(sql, conn);
                    using SqlDataReader r = cmd.ExecuteReader();

                    while (r.Read())
                    {
                        var item = new ListViewItem(r["Id"].ToString());
                        item.SubItems.Add(r["StatusName"].ToString());
                        item.SubItems.Add(r["FullAddr"].ToString());
                        item.SubItems.Add(Convert.ToDateTime(r["CreationDate"]).ToString("dd.MM.yyyy"));
                        item.SubItems.Add(Convert.ToDateTime(r["DeliveryDate"]).ToString("dd.MM.yyyy"));

                        listView1.Items.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка БД: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private int? SelectedOrderId()
        {
            if (listView1.SelectedItems.Count == 0) return null;
            return int.Parse(listView1.SelectedItems[0].Text);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!_admin) return;
            OpenEdit(null);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!_admin) return;
            var id = SelectedOrderId();
            if (id == null)
            {
                MessageBox.Show("Выберите заказ.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenEdit(id.Value);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!_admin) return;

            var id = SelectedOrderId();
            if (id == null)
            {
                MessageBox.Show("Выберите заказ.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить заказ? Это действие нельзя отменить.",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            using (SqlConnection conn = new SqlConnection(_cn))
            {
                try
                {
                    conn.Open();

                    using var tx = conn.BeginTransaction();

                    using (var delItems = new SqlCommand("DELETE FROM dbo.ProductInOrder WHERE OrderId=@id", conn, tx))
                    {
                        delItems.Parameters.AddWithValue("@id", id.Value);
                        delItems.ExecuteNonQuery();
                    }

                    using (var delOrder = new SqlCommand("DELETE FROM dbo.[Order] WHERE Id=@id", conn, tx))
                    {
                        delOrder.Parameters.AddWithValue("@id", id.Value);
                        delOrder.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            LoadOrders();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void OpenEdit(int? id)
        {
            if (Application.OpenForms["Form5"] != null) return;

            var f = new Form5(id, _currentUserId);
            f.Owner = this;
            if (f.ShowDialog() == DialogResult.OK)
                LoadOrders();
        }
    }
}
