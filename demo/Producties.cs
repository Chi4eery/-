using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace demo
{
    public partial class Producties : UserControl
    {
        private static readonly Color BaseCardColor = Color.FromArgb(15, 31, 47);
        private static readonly Color SelectedCardColor = Color.FromArgb(27, 57, 83);
        private static readonly Color OutOfStockColor = Color.FromArgb(40, 74, 99);
        private static readonly Color HotDiscountColor = Color.FromArgb(33, 81, 74);

        private Color _businessBackColor = BaseCardColor;
        private bool _isSelected;

        public Producties()
        {
            InitializeComponent();
            DoubleBuffered = true;
            pbPhoto.SizeMode = PictureBoxSizeMode.Zoom;
        }

        // category добавили, stock сделал decimal (в БД часто decimal)
        public void FillData(
            string category,
            string title,
            string desc,
            string prod,
            string prov,
            decimal price,
            decimal discount,     // скидка decimal
            string unit,
            decimal stock,        // остаток decimal
            string photoRelPath
        )
        {
            // Заголовок по шаблону: "Категория | Наименование"
            lblTitle.Text = $"{category} | {title}";
            lblDesc.Text = desc;

            lblProducer.Text = "Производитель: " + prod;
            lblProvider.Text = "Поставщик: " + prov;
            lblUnit.Text = "Ед. измерения: " + unit;
            lblStock.Text = "На складе: " + stock.ToString("0.##");

            // Скидка: в ТЗ показывается как проценты.
            // Если в БД скидка хранится как 0.15 -> переведём в 15
            decimal discountPercent = discount <= 1 ? discount * 100m : discount;
            lblDiscount.Text = discountPercent > 0 ? $"{discountPercent:0.##}%" : "";
            lblDiscount.Visible = discountPercent > 0;

            // Цена + зачёркнутая старая
            if (discountPercent > 0)
            {
                decimal newPrice = price * (1 - discountPercent / 100m);
                lblPrice.Text = $"Цена: {newPrice:N2} руб.";

                lblOldPrice.Text = price.ToString("N2");
                lblOldPrice.Visible = true;
                lblOldPrice.Font = new Font("Bahnschrift", 9.5F, FontStyle.Strikeout);
                lblOldPrice.ForeColor = Color.FromArgb(153, 178, 201);
            }
            else
            {
                lblPrice.Text = $"Цена: {price:N2} руб.";
                lblOldPrice.Visible = false;
            }

            // Фото (не блокируем файл) + заглушка images\Res\picture.png
            LoadPhoto(photoRelPath);

            // Подсветка по ТЗ
            if (stock <= 0)
            {
                _businessBackColor = OutOfStockColor;
            }
            else if (discountPercent > 15)
            {
                _businessBackColor = HotDiscountColor;
            }
            else
            {
                _businessBackColor = BaseCardColor;
            }

            SetSelected(_isSelected);
        }

        private void LoadPhoto(string photoRelPath)
        {
            try
            {
                string full = null;

                if (!string.IsNullOrWhiteSpace(photoRelPath))
                {
                    string rel = photoRelPath.Trim().Replace('/', Path.DirectorySeparatorChar);
                    string candidate = Path.Combine(Application.StartupPath, rel);
                    if (File.Exists(candidate))
                    {
                        full = candidate;
                    }
                    else if (!rel.StartsWith("images" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    {
                        string altCandidate = Path.Combine(Application.StartupPath, "images", rel);
                        if (File.Exists(altCandidate))
                            full = altCandidate;
                    }
                }

                if (full == null)
                {
                    string stub = Path.Combine(Application.StartupPath, "images", "Res", "picture.png");
                    if (File.Exists(stub)) full = stub;
                }

                if (full == null)
                {
                    pbPhoto.Image = null;
                    return;
                }

                using var fs = new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                pbPhoto.Image = Image.FromStream(fs);
            }
            catch
            {
                pbPhoto.Image = null;
            }
        }

        public void SetSelected(bool selected)
        {
            _isSelected = selected;
            BackColor = selected ? SelectedCardColor : _businessBackColor;
        }

        private void Producties_Load(object sender, EventArgs e) { }
    }
}
