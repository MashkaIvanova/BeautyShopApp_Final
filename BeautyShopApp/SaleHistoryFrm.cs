using System;
using System.Linq;
using System.Windows.Forms;

namespace BeautyShopApp
{
    public partial class SaleHistoryFrm : Form
    {
        // Товар, который передаётся с главной формы при открытии
        public Product prod { get; set; }

        public SaleHistoryFrm()
        {
            InitializeComponent();
        }

        // Метод загрузки продаж для выбранного товара
        private void UpdateSales()
        {
            if (ProductCmb.SelectedItem == null) return;

            Product selectedPrd = (Product)ProductCmb.SelectedItem;
            TitleLbl.Text = $"История продаж товара: {selectedPrd.Title}";

            // Формируем список продаж (дата и количество) по убыванию даты
            var sales = Program.db.ProductSales
                .Where(s => s.ProductID == selectedPrd.ID)
                .OrderByDescending(s => s.SaleDate)
                .Select(s => new
                {
                    Дата_продажи = s.SaleDate,
                    Количество = s.Quantity
                })
                .ToList();

            dataGridView1.DataSource = sales;
        }

        private void SaleHistoryFrm_Load(object sender, EventArgs e)
        {
            // Загружаем все товары в выпадающий список
            var products = Program.db.Products
                .OrderBy(p => p.Title)
                .ToList();

            ProductCmb.DataSource = products;
            ProductCmb.DisplayMember = "Title";
            ProductCmb.ValueMember = "ID";

            // Выбираем в списке тот товар, который передали с главной формы
            if (prod != null)
            {
                ProductCmb.SelectedValue = prod.ID;
            }

            UpdateSales();
        }

        private void ProductCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSales();
        }
    }
}
