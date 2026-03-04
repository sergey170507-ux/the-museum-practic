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
    public partial class HistoryForm : Form
    {
        DataBase db = new DataBase();

        public HistoryForm()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                // Получаем логин текущего пользователя
                string login = LoginForm.CurrentLogin;

                // SQL запрос для заказов текущего пользователя
                string query = @"
                    SELECT 
                        OrderID AS 'Номер заказа',
                        ExcursionType AS 'Экскурсия',
                        ExcursionDate AS 'Дата',
                        ExcursionTime AS 'Время',
                        TicketPrice AS 'Цена',
                        TicketStatus AS 'Статус',
                        OrderTime AS 'Заказано'
                    FROM TicketOrders 
                    WHERE UserLogin = @login
                    ORDER BY OrderTime DESC";

                SqlConnection connection = db.GetConnection();
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@login", login);

                db.openConnection();

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvOrders.DataSource = table;

                // Настройка внешнего вида таблицы
                dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvOrders.ReadOnly = true;
                dgvOrders.AllowUserToAddRows = false;
                dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                db.closeConnection();

                // Если заказов нет
                if (table.Rows.Count == 0)
                {
                    MessageBox.Show("У вас пока нет заказов", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                db.closeConnection();
                MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders(); // Обновляем список
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }

        // Двойной клик по заказу - показать детали (опционально)
        private void dgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int orderId = Convert.ToInt32(dgvOrders.Rows[e.RowIndex].Cells["Номер заказа"].Value);
                MessageBox.Show($"Информация о заказе #{orderId}", "Детали заказа",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
