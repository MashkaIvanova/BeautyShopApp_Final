using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BeautyShopApp
{
    public partial class MainForm : Form
    {
        List<NewProduct> lstFormatData;

        // Переменные для хранения текущих условий поиска, сортировки и фильтрации
        string search = "";
        string sort = "Без сортировки";
        string filtr = "Все производители";

        public MainForm()
        {
            InitializeComponent();
        }

        // Метод подготовки, фильтрации, поиска и сортировки данных
        public void Podgotovka()
        {
            lstFormatData = new List<NewProduct>();

            foreach (Product prd in Program.db.Products)
            {
                NewProduct newPrd = new NewProduct(prd);
                lstFormatData.Add(newPrd);
            }

            // 1. Фильтрация по производителю
            if (filtr != "Все производители")
            {
                lstFormatData = lstFormatData
                    .Where(p => p.Manufacturer == filtr)
                    .ToList();
            }

            // 2. Поиск по названию
            if (search != "")
            {
                lstFormatData = lstFormatData
                    .Where(p => p.Title.ToLower().Contains(search.ToLower()))
                    .ToList();

                if (lstFormatData.Count == 0)
                {
                    MessageBox.Show("Строка " + search + " нигде не найдена!");
                }
            }

            // 3. Сортировка по выбранному полю
            if (sort != "Без сортировки")
            {
                if (sort == "Название")
                {
                    if (!DownChk.Checked)
                        lstFormatData = lstFormatData.OrderBy(p => p.Title).ToList();
                    else
                        lstFormatData = lstFormatData.OrderByDescending(p => p.Title).ToList();
                }

                if (sort == "Стоимость")
                {
                    if (!DownChk.Checked)
                        lstFormatData = lstFormatData.OrderBy(p => p.Cost).ToList();
                    else
                        lstFormatData = lstFormatData.OrderByDescending(p => p.Cost).ToList();
                }
            }

            // Вывод количества найденных товаров и обновление таблицы
            RangeLbl.Text = $"Всего выбрано товаров {lstFormatData.Count}.";
            newProductBindingSource.DataSource = lstFormatData;
            dataGridView1.DataSource = newProductBindingSource;

        }

        private void MainFrm_Load(object sender, EventArgs e)
        {
            // Устанавливаем начальную сортировку
            SortCmb.SelectedIndex = 0;

            // Загружаем список производителей из базы данных
            List<string> lstFiltr = Program.db.Manufacturers
                .Select(a => a.Name)
                .OrderBy(s => s)
                .ToList();
            lstFiltr.Insert(0, "Все производители");

            // Передаём список производителей в выпадающий список
            FiltrCmb.DataSource = lstFiltr;
            FiltrCmb.SelectedIndex = 0;

            Podgotovka();
        }

        // Поиск при вводе текста
        private void SearchTxt_TextChanged(object sender, EventArgs e)
        {
            search = SearchTxt.Text;
            Podgotovka();
        }

        // Выбор способа сортировки
        private void SortCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            sort = SortCmb.Text;
            Podgotovka();
        }

        // Переключение галочки "по убыванию"
        private void DownChk_CheckedChanged(object sender, EventArgs e)
        {
            Podgotovka();
        }

        // Выбор производителя для фильтрации
        private void FiltrCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtr = FiltrCmb.Text;
            Podgotovka();
        }

        // Покраска неактивных товаров в серый цвет
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dataGridView1[8, e.RowIndex].Value == null) return;

            bool isActive = (bool)dataGridView1[8, e.RowIndex].Value;
            if (isActive == false)
            {
                e.CellStyle.BackColor = Color.LightGray;
            }
        }

        private void SortCmb_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void DownChk_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void DelBtn_Click(object sender, EventArgs e)
        {
            // Проверяем, выбрана ли строка в таблице
            if (newProductBindingSource.Current == null) return;

            // Получаем выбранный объект из таблицы и находим его в базе данных по ID
            NewProduct newPrd = (NewProduct)newProductBindingSource.Current;
            Product prd = Program.db.Products.Find(newPrd.ID);

            if (prd == null) return;

            // Проверка 1: есть ли у товара продажи (по ТЗ удалять такие товары запрещено)
            if (prd.ProductSales.Count > 0)
            {
                MessageBox.Show("У товара есть история продаж, удаление запрещено!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка 2: есть ли у товара прикреплённые (дополнительные) товары
            if (prd.Product1.Count > 0)
            {
                MessageBox.Show("У товара есть прикреплённые товары, сначала удалите их!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Спрашиваем подтверждение у пользователя
            DialogResult dr = MessageBox.Show($"Удалить товар «{prd.Title}»?", "Удаление товара", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    Program.db.Products.Remove(prd);
                    Program.db.SaveChanges();
                    Podgotovka(); // обновляем таблицу
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
                }
            }
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            AddEditProductFrm form = new AddEditProductFrm();
            form.prod = null;
            DialogResult dr = form.ShowDialog();
            if (dr == DialogResult.OK)
            {
                Podgotovka();
            }
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (newProductBindingSource.Current == null) return;

            NewProduct newprod = (NewProduct)newProductBindingSource.Current;
            Product prod = Program.db.Products.Find(newprod.ID);

            AddEditProductFrm frm = new AddEditProductFrm();
            frm.prod = prod;

            DialogResult dr = frm.ShowDialog();
            if (dr == DialogResult.OK)
            {
                Podgotovka();
            }
        }

        private void CostChangeBtn_Click(object sender, EventArgs e)
        {
            // Проверяем, выделены ли строки в таблице
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выделите в таблице товары, стоимость которых нужно изменить!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            CostChangeFrm frm = new CostChangeFrm();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Проходим по всем выделенным строкам таблицы
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    NewProduct newPrd = (NewProduct)row.DataBoundItem;
                    if (newPrd != null)
                    {
                        Product prd = Program.db.Products.Find(newPrd.ID);
                        if (prd != null)
                        {
                            prd.Cost += frm.DeltaCost;
                            // Защита от отрицательной цены
                            if (prd.Cost < 0) prd.Cost = 0;
                        }
                    }
                }

                Program.db.SaveChanges();
                Podgotovka();
            }

        }

        private void AttachedProductBtn_Click(object sender, EventArgs e)
        {
            if (newProductBindingSource.Current == null) return;

            NewProduct newprd = (NewProduct)newProductBindingSource.Current;
            Product prod = Program.db.Products.Find(newprd.ID);

            AttachedProductFrm form = new AttachedProductFrm();
            form.prod = prod;

            DialogResult dr = form.ShowDialog();
            if (dr == DialogResult.OK)
            {
                Podgotovka();
            }

        }

        private void SaleHistoryBtn_Click(object sender, EventArgs e)
        {
            if (newProductBindingSource.Current == null) return;

            NewProduct newprd = (NewProduct)newProductBindingSource.Current;
            Product prod = Program.db.Products.Find(newprd.ID);

            SaleHistoryFrm form = new SaleHistoryFrm();
            form.prod = prod;
            form.ShowDialog();
        }
    }
}
