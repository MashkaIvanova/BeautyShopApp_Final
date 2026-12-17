using System;
using System.Linq;
using System.Windows.Forms;

namespace BeautyShopApp
{
    public partial class AttachedProductFrm : Form
    {
        // Основной товар, который передаётся с главной формы
        public Product prod { get; set; }

        public AttachedProductFrm()
        {
            InitializeComponent();
        }

        // Метод обновления таблицы прикреплённых товаров
        private void UpdateGrid()
        {
            // Превращаем прикреплённые товары в список NewProduct для красивого вывода в таблицу
            var attachedList = prod.Product1
                .Select(p => new NewProduct(p))
                .ToList();

            newProductBindingSource.DataSource = attachedList;
        }

        private void AttachedProductFrm_Load(object sender, EventArgs e)
        {
            TitleLbl.Text = $"Товары, рекомендованные для: {prod.Title}";
            UpdateGrid();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            AddEditAttachedFrm frm = new AddEditAttachedFrm();
            frm.MainProduct = prod;

            if (frm.ShowDialog() == DialogResult.OK)
            {
                UpdateGrid();
            }
        }

        private void DelBtn_Click(object sender, EventArgs e)
        {
            if (newProductBindingSource.Current == null) return;

            NewProduct selectedNewPrd = (NewProduct)newProductBindingSource.Current;
            Product attachedPrd = prod.Product1.FirstOrDefault(p => p.ID == selectedNewPrd.ID);

            if (attachedPrd != null)
            {
                DialogResult dr = MessageBox.Show($"Убрать «{attachedPrd.Title}» из рекомендуемых?",
                    "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    prod.Product1.Remove(attachedPrd);
                    Program.db.SaveChanges();
                    UpdateGrid();
                }
            }
        }
    }
}
