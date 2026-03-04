using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace muzey
{
    public partial class LoginForm : Form
    {
        DataBase db = new DataBase();

        // Добавляем статическую переменную для хранения логина
        public static string CurrentLogin = "";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var loginUser = txtLogin.Text;
            var passwordUser = txtPassword.Text;

            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();

            string querystring = $"select UserID, Login, PasswordHash from Users where Login = '{loginUser}' and PasswordHash = '{passwordUser}'";

            SqlCommand command = new SqlCommand(querystring, db.GetConnection());
            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (loginUser == "Admin")
            {
                MessageBox.Show("Вы успешно авторизовались как администратор!", "Успешно!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // СОХРАНЯЕМ ЛОГИН АДМИНА
                CurrentLogin = loginUser;

                AdminForm admin = new AdminForm();
                this.Hide();
                admin.ShowDialog();
            }
            else if (table.Rows.Count == 1)
            {
                int UserID = Convert.ToInt32(table.Rows[0]["UserID"]);

                // СОХРАНЯЕМ ЛОГИН ПОЛЬЗОВАТЕЛЯ
                CurrentLogin = loginUser; // <--- ЭТО ВАЖНО!

                MessageBox.Show("Вы успешно авторизовались", "Успешно!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Скрываем форму авторизации
                this.Hide();

                // Открываем главную форму
                var mainform = new MainForm();
                mainform.ShowDialog();
            }
            else
            {
                MessageBox.Show("Такого аккаунта не существует!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void llblreg_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm registr = new RegisterForm();
            registr.Show();
            this.Hide();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = false;
            btnHide.Visible = true;
            btnShow.Visible = false;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            btnShow.Visible = false;
            txtLogin.MaxLength = 50;
            txtPassword.MaxLength = 50;
        }

        private void btnHide_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            btnShow.Visible = true;
            btnHide.Visible = false;
        }
    }
}
