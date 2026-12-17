using System;
using System.Linq;
using System.Windows.Forms;

namespace BeautyShopApp
{
    public partial class AddEditAttachedFrm : Form
    {
        // Сюда передаётся основной товар, к которому мы добавляем рекомендацию
        public Product MainProduct { get; set; }

        public AddEditAttachedFrm()
        {
            InitializeComponent();
        }

        private void AddEditAttachedFrm_Load(object sender, EventArgs e)
        {
            // Загружаем в список все товары, кроме самого основного товара
            var products = Program.db.Products
                .Where(p => p.ID != MainProduct.ID)
                .OrderBy(p => p.Title)
                .ToList();

            ProductCmb.DataSource = products;
            ProductCmb.DisplayMember = "Title"; // показываем названия
            ProductCmb.ValueMember = "ID";      // храним ID
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (ProductCmb.SelectedItem == null) return;

            Product selectedPrd = (Product)ProductCmb.SelectedItem;

            // Проверяем, не добавлен ли уже этот товар в рекомендуемые
            if (MainProduct.Product1.Any(p => p.ID == selectedPrd.ID))
            {
                MessageBox.Show("Этот товар уже есть в списке рекомендуемых!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Прикрепляем выбранный товар к основному и сохраняем в БД
            MainProduct.Product1.Add(selectedPrd);
            Program.db.SaveChanges();

            DialogResult = DialogResult.OK;
        }
    }
}
