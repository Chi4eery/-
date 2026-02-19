using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace demo
{
    public partial class Form5 : Form
    {
        private readonly string podkl =
            @"Data Source=localhost\SQLEXPRESS;Initial Catalog=SportsShopDB;Integrated Security=True;TrustServerCertificate=True";

        private readonly int? _id;
        private readonly int? _currentUserId;
        private bool _orderHasUserIdColumn = true;
        private bool _orderHasReceiptCodeColumn = true;

        public Form5(int? id, int? currentUserId)
        {
            InitializeComponent();
            _id = id;
            _currentUserId = currentUserId;

            LoadLists();

            if (_id != null)
            {
                Text = "Редактирование заказа";
                LoadOrderData();
                btnDelete.Visible = true;
            }
            else
            {
                Text = "Добавление заказа";
                btnDelete.Visible = false;
            }
        }

        private void LoadLists()
        {
            using (SqlConnection conn = new SqlConnection(podkl))
            {
                try
                {
                    conn.Open();
                    _orderHasUserIdColumn = HasOrderColumn(conn, "UserId");
                    _orderHasReceiptCodeColumn = HasOrderColumn(conn, "ReceiptCode");

                    var da1 = new SqlDataAdapter("SELECT Id, Name FROM dbo.OrderStatus ORDER BY Id", conn);
                    var dt1 = new DataTable();
                    da1.Fill(dt1);
                    cmbStatus.DataSource = dt1;
                    cmbStatus.DisplayMember = "Name";
                    cmbStatus.ValueMember = "Id";

                    var da2 = new SqlDataAdapter(
                        "SELECT Id, (City + ', ' + Street) AS Addr FROM dbo.PickUpPoint ORDER BY City, Street", conn);
                    var dt2 = new DataTable();
                    da2.Fill(dt2);
                    cmbPoint.DataSource = dt2;
                    cmbPoint.DisplayMember = "Addr";
                    cmbPoint.ValueMember = "Id";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки списков: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadOrderData()
        {
            using (SqlConnection conn = new SqlConnection(podkl))
            {
                try
                {
                    conn.Open();
                    using SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.[Order] WHERE Id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", _id.Value);

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            cmbStatus.SelectedValue = r["StatusId"];
                            cmbPoint.SelectedValue = r["PickUpPointId"];
                            dtpOrder.Value = Convert.ToDateTime(r["CreationDate"]);
                            dtpDelivery.Value = Convert.ToDateTime(r["DeliveryDate"]);
                        }
                    }

                    txtArticle.Text = LoadOrderArticle(conn, _id.Value);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки данных заказа: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string article = txtArticle.Text.Trim();
            if (string.IsNullOrWhiteSpace(article))
            {
                MessageBox.Show("Введите артикул товара!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpDelivery.Value.Date < dtpOrder.Value.Date)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_id == null && _orderHasUserIdColumn && !_currentUserId.HasValue)
            {
                MessageBox.Show("Не удалось определить пользователя для заказа. Перезайдите в систему.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(podkl))
            {
                try
                {
                    conn.Open();

                    int? productId = FindProductIdByArticle(conn, article);
                    if (!productId.HasValue)
                    {
                        MessageBox.Show("Товар с таким артикулом не найден.", "Внимание",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using SqlTransaction tx = conn.BeginTransaction();
                    try
                    {
                        int orderId;
                        if (_id == null)
                        {
                            var columns = new List<string> { "CreationDate", "DeliveryDate", "PickUpPointId", "StatusId" };
                            var values = new List<string> { "@d1", "@d2", "@p", "@s" };

                            if (_orderHasUserIdColumn)
                            {
                                columns.Add("UserId");
                                values.Add("@uid");
                            }

                            if (_orderHasReceiptCodeColumn)
                            {
                                columns.Add("ReceiptCode");
                                values.Add("@rc");
                            }

                            string insertSql =
                                $"INSERT INTO dbo.[Order] ({string.Join(", ", columns)}) " +
                                $"VALUES ({string.Join(", ", values)}); " +
                                "SELECT CAST(SCOPE_IDENTITY() AS int);";

                            using SqlCommand insertCmd = new SqlCommand(insertSql, conn, tx);
                            insertCmd.Parameters.AddWithValue("@d1", dtpOrder.Value.Date);
                            insertCmd.Parameters.AddWithValue("@d2", dtpDelivery.Value.Date);
                            insertCmd.Parameters.AddWithValue("@p", cmbPoint.SelectedValue);
                            insertCmd.Parameters.AddWithValue("@s", cmbStatus.SelectedValue);
                            if (_orderHasUserIdColumn)
                            {
                                insertCmd.Parameters.AddWithValue("@uid", _currentUserId.Value);
                            }
                            if (_orderHasReceiptCodeColumn)
                            {
                                insertCmd.Parameters.AddWithValue("@rc", GenerateReceiptCode(conn, tx));
                            }

                            orderId = Convert.ToInt32(insertCmd.ExecuteScalar());
                        }
                        else
                        {
                            const string updateSql = @"
UPDATE dbo.[Order]
SET CreationDate=@d1, DeliveryDate=@d2, PickUpPointId=@p, StatusId=@s
WHERE Id=@id";

                            using SqlCommand updateCmd = new SqlCommand(updateSql, conn, tx);
                            updateCmd.Parameters.AddWithValue("@id", _id.Value);
                            updateCmd.Parameters.AddWithValue("@d1", dtpOrder.Value.Date);
                            updateCmd.Parameters.AddWithValue("@d2", dtpDelivery.Value.Date);
                            updateCmd.Parameters.AddWithValue("@p", cmbPoint.SelectedValue);
                            updateCmd.Parameters.AddWithValue("@s", cmbStatus.SelectedValue);
                            updateCmd.ExecuteNonQuery();

                            orderId = _id.Value;
                        }

                        UpsertOrderProduct(conn, tx, orderId, productId.Value);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }

                    MessageBox.Show("Данные успешно сохранены!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_id == null) return;

            if (MessageBox.Show("Удалить заказ? Это действие нельзя отменить.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            using (SqlConnection conn = new SqlConnection(podkl))
            {
                try
                {
                    conn.Open();
                    using SqlTransaction tx = conn.BeginTransaction();

                    using SqlCommand delItems = new SqlCommand(
                        "DELETE FROM dbo.ProductInOrder WHERE OrderId = @id",
                        conn, tx);
                    delItems.Parameters.AddWithValue("@id", _id.Value);
                    delItems.ExecuteNonQuery();

                    using SqlCommand delOrder = new SqlCommand(
                        "DELETE FROM dbo.[Order] WHERE Id = @id",
                        conn, tx);
                    delOrder.Parameters.AddWithValue("@id", _id.Value);
                    delOrder.ExecuteNonQuery();

                    tx.Commit();

                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Выйти без сохранения?", "Вопрос",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }

        private static bool HasOrderColumn(SqlConnection conn, string columnName)
        {
            using SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(1) FROM sys.columns WHERE object_id = OBJECT_ID('dbo.[Order]') AND name = @name",
                conn);
            cmd.Parameters.AddWithValue("@name", columnName);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        private static int? FindProductIdByArticle(SqlConnection conn, string article)
        {
            using SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 Id FROM dbo.Product WHERE Article = @article",
                conn);
            cmd.Parameters.AddWithValue("@article", article);

            object result = cmd.ExecuteScalar();
            if (result == null || result == DBNull.Value) return null;
            return Convert.ToInt32(result);
        }

        private static string LoadOrderArticle(SqlConnection conn, int orderId)
        {
            using SqlCommand cmd = new SqlCommand(
                @"SELECT TOP 1 p.Article
                  FROM dbo.ProductInOrder pio
                  JOIN dbo.Product p ON p.Id = pio.ProductId
                  WHERE pio.OrderId = @id
                  ORDER BY pio.Id",
                conn);
            cmd.Parameters.AddWithValue("@id", orderId);

            object result = cmd.ExecuteScalar();
            if (result == null || result == DBNull.Value) return string.Empty;
            return result.ToString() ?? string.Empty;
        }

        private static void UpsertOrderProduct(SqlConnection conn, SqlTransaction tx, int orderId, int productId)
        {
            using SqlCommand deleteCmd = new SqlCommand(
                "DELETE FROM dbo.ProductInOrder WHERE OrderId=@oid",
                conn, tx);
            deleteCmd.Parameters.AddWithValue("@oid", orderId);
            deleteCmd.ExecuteNonQuery();

            using SqlCommand insertCmd = new SqlCommand(
                @"INSERT INTO dbo.ProductInOrder (OrderId, ProductId, Amount)
                  VALUES (@oid, @pid, 1)",
                conn, tx);
            insertCmd.Parameters.AddWithValue("@oid", orderId);
            insertCmd.Parameters.AddWithValue("@pid", productId);
            insertCmd.ExecuteNonQuery();
        }

        private static string GenerateReceiptCode(SqlConnection conn, SqlTransaction tx)
        {
            using SqlCommand maxCmd = new SqlCommand(
                @"SELECT ISNULL(MAX(TRY_CONVERT(int, RIGHT(ReceiptCode, 6))), 0) + 1
                  FROM dbo.[Order]
                  WHERE ReceiptCode LIKE 'RCPT[0-9][0-9][0-9][0-9][0-9][0-9]'",
                conn, tx);

            int next = Convert.ToInt32(maxCmd.ExecuteScalar());
            if (next < 1) next = 1;

            for (int attempt = 0; attempt < 1_000_000; attempt++)
            {
                int number = ((next - 1 + attempt) % 1_000_000) + 1;
                string code = $"RCPT{number:000000}";
                if (!ReceiptCodeExists(conn, tx, code))
                {
                    return code;
                }
            }

            throw new InvalidOperationException("Не удалось сгенерировать уникальный код получения.");
        }

        private static bool ReceiptCodeExists(SqlConnection conn, SqlTransaction tx, string receiptCode)
        {
            using SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(1) FROM dbo.[Order] WHERE ReceiptCode = @code",
                conn, tx);
            cmd.Parameters.AddWithValue("@code", receiptCode);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }
}
