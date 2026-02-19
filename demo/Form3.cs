using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace demo
{
    public partial class Form3 : Form
    {
        private readonly string cn = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=SportsShopDB;Integrated Security=True;TrustServerCertificate=True";

        private readonly int? _id;

        private string _imgRelPath = @"images\Res\picture.png";
        private string _oldImgRelPath = @"images\Res\picture.png";

        public Form3(int? id)
        {
            InitializeComponent();
            _id = id;

            Text = _id == null ? "Добавление товара" : "Редактирование товара";

            LoadDictionaries();
            LoadPreviewImage(_imgRelPath);

            if (_id != null)
                LoadProductData();
        }

        private void LoadDictionaries()
        {
            using (SqlConnection c = new SqlConnection(cn))
            {
                c.Open();

                cmbCategory.DataSource = LoadTable(c, "SELECT Id, Name FROM dbo.Category ORDER BY Name");
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "Id";

                cmbProducer.DataSource = LoadTable(c, "SELECT Id, Name FROM dbo.Producer ORDER BY Name");
                cmbProducer.DisplayMember = "Name";
                cmbProducer.ValueMember = "Id";

                cmbProvider.DataSource = LoadTable(c, "SELECT Id, Name FROM dbo.Provider ORDER BY Name");
                cmbProvider.DisplayMember = "Name";
                cmbProvider.ValueMember = "Id";

                cmbUnit.DataSource = LoadTable(c, "SELECT Id, Name FROM dbo.Unit ORDER BY Name");
                cmbUnit.DisplayMember = "Name";
                cmbUnit.ValueMember = "Id";
            }
        }

        private DataTable LoadTable(SqlConnection c, string sql)
        {
            using var da = new SqlDataAdapter(sql, c);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        private void LoadProductData()
        {
            using (SqlConnection c = new SqlConnection(cn))
            {
                c.Open();
                using var cmd = new SqlCommand("SELECT * FROM dbo.Product WHERE Id=@id", c);
                cmd.Parameters.AddWithValue("@id", _id.Value);

                using var r = cmd.ExecuteReader();
                if (!r.Read()) return;

                txtTitle.Text = r["Name"]?.ToString();
                txtDescription.Text = r["Description"]?.ToString();
                txtPrice.Text = r["Price"]?.ToString();
                txtStock.Text = r["AmountInStock"]?.ToString();
                txtDiscount.Text = r["Discount"]?.ToString();

                cmbCategory.SelectedValue = Convert.ToInt32(r["CategoryId"]);
                cmbProducer.SelectedValue = Convert.ToInt32(r["ProducerId"]);
                cmbProvider.SelectedValue = Convert.ToInt32(r["ProviderId"]);
                cmbUnit.SelectedValue = Convert.ToInt32(r["UnitId"]);

                _imgRelPath = r["Photo"] == DBNull.Value || string.IsNullOrWhiteSpace(r["Photo"].ToString())
                    ? @"images\Res\picture.png"
                    : r["Photo"].ToString();

                _oldImgRelPath = _imgRelPath;

                LoadPreviewImage(_imgRelPath);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string name = (txtTitle.Text ?? "").Trim();
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Введите название товара!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!TryParseDecimal(txtPrice.Text, out decimal price) || price < 0)
                {
                    MessageBox.Show("Цена введена неверно или отрицательная!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!TryParseDecimal(txtStock.Text, out decimal stock) || stock < 0)
                {
                    MessageBox.Show("Количество введено неверно или отрицательное!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!TryParseDecimal(txtDiscount.Text, out decimal disc) || disc < 0)
                {
                    MessageBox.Show("Скидка введена неверно или отрицательная!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbCategory.SelectedValue == null || cmbProducer.SelectedValue == null ||
                    cmbProvider.SelectedValue == null || cmbUnit.SelectedValue == null)
                {
                    MessageBox.Show("Выберите категорию, производителя, поставщика и единицу измерения!",
                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int catId = (int)cmbCategory.SelectedValue;
                int prodId = (int)cmbProducer.SelectedValue;
                int provId = (int)cmbProvider.SelectedValue;
                int unitId = (int)cmbUnit.SelectedValue;

                if (string.IsNullOrWhiteSpace(_imgRelPath))
                    _imgRelPath = @"images\Res\picture.png";

                using (SqlConnection c = new SqlConnection(cn))
                {
                    c.Open();

                    string sqlInsert = @"
DECLARE @nextId int = ISNULL((SELECT MAX(Id) FROM dbo.Product), 0) + 1;
DECLARE @art nvarchar(10) = 'SP' + RIGHT('00000000' + CAST(@nextId AS varchar(8)), 8);

INSERT INTO dbo.Product
(Article, Name, UnitId, Price, ProviderId, ProducerId, CategoryId, Discount, AmountInStock, [Description], Photo)
VALUES
(@art, @n, @unit, @p, @prov, @prod, @cat, @dsc, @s, @d, @ph);
";

                    string sqlUpdate = @"
UPDATE dbo.Product
SET Name=@n,
    UnitId=@unit,
    Price=@p,
    ProviderId=@prov,
    ProducerId=@prod,
    CategoryId=@cat,
    Discount=@dsc,
    AmountInStock=@s,
    [Description]=@d,
    Photo=@ph
WHERE Id=@id;
";

                    using var cmd = new SqlCommand(_id == null ? sqlInsert : sqlUpdate, c);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@p", price);
                    cmd.Parameters.AddWithValue("@s", stock);
                    cmd.Parameters.AddWithValue("@d", (txtDescription.Text ?? "").Trim());
                    cmd.Parameters.AddWithValue("@dsc", disc);
                    cmd.Parameters.AddWithValue("@ph", _imgRelPath.Trim());

                    cmd.Parameters.AddWithValue("@cat", catId);
                    cmd.Parameters.AddWithValue("@prod", prodId);
                    cmd.Parameters.AddWithValue("@prov", provId);
                    cmd.Parameters.AddWithValue("@unit", unitId);

                    if (_id != null)
                        cmd.Parameters.AddWithValue("@id", _id.Value);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Сохранено!", "ОК", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSelectPhoto_Click(object sender, EventArgs e)
        {
            try
            {
                using OpenFileDialog ofd = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png" };
                if (ofd.ShowDialog() != DialogResult.OK) return;

                using (var temp = Image.FromFile(ofd.FileName))
                {
                    if (temp.Width > 300 || temp.Height > 200)
                    {
                        MessageBox.Show("Фото не должно превышать 300×200 пикселей!", "Внимание",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string resDir = Path.Combine(Application.StartupPath, "images", "Res");
                if (!Directory.Exists(resDir))
                    Directory.CreateDirectory(resDir);

                // удаляем старую картинку (если не заглушка)
                DeleteOldImageIfNeeded(_imgRelPath);

                string fileName = Path.GetFileName(ofd.FileName);
                string destPath = Path.Combine(resDir, fileName);

                File.Copy(ofd.FileName, destPath, true);

                _imgRelPath = Path.Combine("images", "Res", fileName);
                LoadPreviewImage(_imgRelPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка выбора фото: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteOldImageIfNeeded(string oldRel)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(oldRel)) return;

                string norm = oldRel.Replace('/', '\\').ToLowerInvariant();
                if (norm.EndsWith(@"\picture.png")) return; // заглушку не удаляем

                string full = Path.Combine(Application.StartupPath, oldRel.Replace('/', Path.DirectorySeparatorChar));
                if (File.Exists(full))
                    File.Delete(full);
            }
            catch { }
        }

        private void LoadPreviewImage(string relativePath)
        {
            try
            {
                pbPhoto.SizeMode = PictureBoxSizeMode.Zoom;

                string rel = (relativePath ?? "").Trim().Replace('/', Path.DirectorySeparatorChar);
                string fullPath = Path.Combine(Application.StartupPath, rel);

                if (!File.Exists(fullPath))
                {
                    string stub = Path.Combine(Application.StartupPath, "images", "Res", "picture.png");
                    if (File.Exists(stub)) fullPath = stub;
                    else { pbPhoto.Image = null; return; }
                }

                using var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                pbPhoto.Image = Image.FromStream(fs);
            }
            catch { pbPhoto.Image = null; }
        }

        private bool TryParseDecimal(string s, out decimal value)
        {
            s = (s ?? "").Trim().Replace(',', '.');
            return decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Выйти без сохранения?", "Вопрос", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Close();
        }

        private void Form3_Load(object sender, EventArgs e) { }
        private void txtTitle_TextChanged(object sender, EventArgs e) { }
    }
}
