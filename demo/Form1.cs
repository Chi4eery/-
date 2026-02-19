using demo;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace demo
{
    public partial class Form1 : Form
    {
        // НИЖЕ СТРОКА ДЛЯ ПОДКЛЮЧЕНИЯ БД, КОТОРУЮ МЫ СОЗДАЛИ РАНЕЕ, НАЗВАНИЕ СЕРВЕРА ПОСМОТРИТЕ В СВОЙСТВАХ В SSMS 22(У МЕНЯ ТАКОЕ - WIN-PUURG92IVC5\SQLEXPRESS У ВАС МОЖЕТ НАЗЫВАТЬСЯ ИНАЧЕ!!!!)
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=SportsShopDB;Integrated Security=True;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();
        }

        // НИЖЕ КОД ДЛЯ Кнопки ВОЙТИ
        private void button1_Click(object sender, EventArgs e)
        {
            // Проверка на пустые поля
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT Id, RoleId, Surname, Name, Patronimic FROM [User] WHERE Login = @log AND [Password] = @pass";
                    using var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@log", textBox1.Text);
                    cmd.Parameters.AddWithValue("@pass", textBox2.Text);

                    using var reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        int userId = reader.GetInt32(0);
                        int roleId = reader.GetInt32(1);
                        string patronymic = reader.IsDBNull(4) ? "" : reader.GetString(4);
                        string fio = $"{reader.GetString(2)} {reader.GetString(3)} {patronymic}".Trim();

                        MessageBox.Show("Авторизация прошла успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Form2 f = new Form2(roleId, fio, userId);
                        f.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка подключения к базе данных: " + ex.Message);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2(3, "Гость", null);
            f.Show();
            this.Hide(); // Скрываем окно авторизации
        }
    }
}