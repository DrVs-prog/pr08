using System;
using System.Drawing;
using System.Windows.Forms;

namespace FormsProject
{
    public partial class GuestForm : Form
    {
        // Цвета из руководства
        private readonly Color primaryColor = Color.White;                     // #FFFFFF - основной фон
        private readonly Color secondaryColor = Color.FromArgb(127, 255, 0);   // #7FFF00 - дополнительный фон
        private readonly Color accentColor = Color.FromArgb(0, 250, 154);      // #00FA9A - акцент

        public GuestForm()
        {
            InitializeComponent();
            ApplyStyle();
            SetupDataGridView();
        }

        private void ApplyStyle()
        {
            // Заголовок формы
            this.Text = "ПР08 Удалённые ветки - Форма гостя";

            // Основной фон формы
            this.BackColor = primaryColor;

            // Применяем шрифт Times New Roman ко всем элементам
            ApplyFontToControls(this.Controls);

            // Применяем цвета к элементам
            ApplyColorsToControls(this.Controls);
        }

        private void ApplyFontToControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                // Применяем Times New Roman
                control.Font = new Font("Times New Roman", control.Font.Size, control.Font.Style);

                // Рекурсивно для вложенных элементов
                if (control.HasChildren)
                {
                    ApplyFontToControls(control.Controls);
                }
            }
        }

        private void ApplyColorsToControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                // Для кнопок используем дополнительный фон
                if (control is Button button)
                {
                    button.BackColor = secondaryColor;
                    button.ForeColor = Color.Black;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderColor = Color.Gray;
                    button.FlatAppearance.BorderSize = 1;
                }

                // Для DataGridView настраиваем цвета
                if (control is DataGridView dgv)
                {
                    dgv.BackgroundColor = primaryColor;
                    dgv.GridColor = Color.LightGray;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = secondaryColor;
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 10F, FontStyle.Bold);
                    dgv.RowHeadersDefaultCellStyle.BackColor = secondaryColor;
                }

                // Для TextBox
                if (control is TextBox textBox)
                {
                    textBox.BackColor = primaryColor;
                    textBox.ForeColor = Color.Black;
                }

                // Для ComboBox
                if (control is ComboBox comboBox)
                {
                    comboBox.BackColor = primaryColor;
                    comboBox.ForeColor = Color.Black;
                }

                // Рекурсивно для вложенных элементов
                if (control.HasChildren)
                {
                    ApplyColorsToControls(control.Controls);
                }
            }
        }

        private void SetupDataGridView()
        {
            dataGridView1.Columns.Add("Id", "ID");
            dataGridView1.Columns.Add("Name", "Название товара");
            dataGridView1.Columns.Add("Price", "Цена");
            dataGridView1.Columns.Add("Category", "Категория");
            dataGridView1.Columns.Add("InStock", "В наличии");

            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = primaryColor;
            dataGridView1.RowHeadersVisible = false;
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            // Акцентная кнопка
            btnViewDetails.BackColor = accentColor;
            MessageBox.Show("Просмотр деталей товара", "Информация",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Возвращаем цвет через секунду
            Timer timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += (s, args) =>
            {
                btnViewDetails.BackColor = secondaryColor;
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
