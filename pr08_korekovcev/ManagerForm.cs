using System;
using System.Windows.Forms;

namespace FormsProject
{
    public partial class ManagerForm : Form
    {
        public ManagerForm()
        {
            InitializeComponent();
            SetupDataGridView();
            SetupComboBoxes();
        }

        private void SetupDataGridView()
        {
            // Настройка DataGridView
            dataGridViewProducts.Columns.Add("Id", "ID");
            dataGridViewProducts.Columns.Add("Name", "Название");
            dataGridViewProducts.Columns.Add("Price", "Цена");
            dataGridViewProducts.Columns.Add("Category", "Категория");
            dataGridViewProducts.Columns.Add("Stock", "Количество");
            dataGridViewProducts.Columns.Add("Supplier", "Поставщик");
            dataGridViewProducts.Columns.Add("LastUpdated", "Обновлено");

            // Настройка внешнего вида
            dataGridViewProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewProducts.BackgroundColor = System.Drawing.Color.White;
            dataGridViewProducts.RowHeadersVisible = false;
            dataGridViewProducts.AllowUserToAddRows = false;
        }

        private void SetupComboBoxes()
        {
            // Заглушки для ComboBox (без реальных данных)
            cmbSortBy.Items.Add("-- Выберите сортировку --");
            cmbFilterCategory.Items.Add("-- Все категории --");
            cmbFilterSupplier.Items.Add("-- Все поставщики --");

            cmbSortBy.SelectedIndex = 0;
            cmbFilterCategory.SelectedIndex = 0;
            cmbFilterSupplier.SelectedIndex = 0;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Поиск: {txtSearch.Text}", "Поиск",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Добавление нового товара", "Добавить",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Редактирование товара", "Редактировать",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Удаление товара", "Удалить",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnApplyFilters_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Применение фильтров и сортировки", "Фильтры",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Экспорт данных", "Экспорт",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
