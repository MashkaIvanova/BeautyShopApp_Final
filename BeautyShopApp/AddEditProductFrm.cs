using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace BeautyShopApp
{
    public partial class AddEditProductFrm : Form
    {
        // Свойство для передачи товара с главной формы (null — если добавление нового)
        public Product prod { get; set; }

        // Переменная для хранения относительного пути к фото (для записи в БД)
        private string currentImagePath = "";

        public AddEditProductFrm()
        {
            InitializeComponent();
        }

        // Загрузка формы
        private void AddEditProductFrm_Load(object sender, EventArgs e)
        {
            // Загружаем список производителей в ComboBox
            ManufacturerCmb.DataSource = Program.db.Manufacturers.ToList();
            ManufacturerCmb.DisplayMember = "Name";
            ManufacturerCmb.ValueMember = "ID";

            if (prod == null)
            {
                // Режим ДОБАВЛЕНИЯ нового товара
                this.Text = "Добавление товара";
                IDTxt.Visible = false;
                IsActiveChk.Checked = true;
                ProductPic.Image = Properties.Resources.beauty_logo;
            }
            else
            {
                // Режим РЕДАКТИРОВАНИЯ существующего товара
                this.Text = "Редактирование товара";
                IDTxt.Text = prod.ID.ToString();
                TitleTxt.Text = prod.Title;
                DescriptionTxt.Text = prod.Description;
                CostTxt.Text = prod.Cost.ToString("F2");
                IsActiveChk.Checked = prod.IsActive;

                if (prod.ManufacturerID.HasValue)
                    ManufacturerCmb.SelectedValue = prod.ManufacturerID.Value;

                // Загружаем фото, если путь указан и файл существует
                if (!string.IsNullOrWhiteSpace(prod.MainImagePath))
                {
                    currentImagePath = prod.MainImagePath.Trim();
                    if (File.Exists(currentImagePath))
                    {
                        // Загружаем через поток, чтобы не блокировать файл на диске
                        using (var fs = new FileStream(currentImagePath, FileMode.Open, FileAccess.Read))
                        {
                            ProductPic.Image = Image.FromStream(fs);
                        }
                    }
                    else
                    {
                        ProductPic.Image = Properties.Resources.beauty_logo;
                    }
                }
                else
                {
                    ProductPic.Image = Properties.Resources.beauty_logo;
                }
            }
        }

        // Кнопка "Выбрать фото"
        private void SelectPicBtn_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Изображения (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png";
            ofd.Title = "Выберите изображение товара";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string folderName = "Товары салона красоты";
                // Создаем папку рядом с .exe, если ее еще нет
                if (!Directory.Exists(folderName))
                    Directory.CreateDirectory(folderName);

                string fileName = Path.GetFileName(ofd.FileName);
                string destPath = Path.Combine(folderName, fileName);

                // Копируем выбранный файл в папку программы (если он еще не оттуда)
                if (Path.GetFullPath(ofd.FileName) != Path.GetFullPath(destPath))
                {
                    File.Copy(ofd.FileName, destPath, true);
                }

                currentImagePath = destPath;

                using (var fs = new FileStream(destPath, FileMode.Open, FileAccess.Read))
                {
                    ProductPic.Image = Image.FromStream(fs);
                }
            }
        }

        // Кнопка "Сохранить"
        private void SaveBtn_Click(object sender, EventArgs e)
        {
            // 1. Проверка заполнения названия
            if (string.IsNullOrWhiteSpace(TitleTxt.Text))
            {
                MessageBox.Show("Введите наименование товара!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Проверка корректности цены
            if (!decimal.TryParse(CostTxt.Text.Replace('.', ','), out decimal cost) || cost < 0)
            {
                MessageBox.Show("Введите корректную положительную стоимость!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Если товар новый — создаем объект и добавляем в контекст БД
            if (prod == null)
            {
                prod = new Product();
                Program.db.Products.Add(prod);
            }

            // 4. Записываем значения из полей формы в объект
            prod.Title = TitleTxt.Text.Trim();
            prod.Description = DescriptionTxt.Text.Trim();
            prod.Cost = cost;
            prod.IsActive = IsActiveChk.Checked;
            prod.MainImagePath = currentImagePath;

            if (ManufacturerCmb.SelectedValue != null)
                prod.ManufacturerID = (int)ManufacturerCmb.SelectedValue;

            // 5. Сохраняем в базу данных
            try
            {
                Program.db.SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Кнопка "Отмена"
        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
