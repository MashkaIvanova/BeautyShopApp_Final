using System;
using System.Windows.Forms;

namespace BeautyShopApp
{
    public partial class CostChangeFrm : Form
    {
        public decimal DeltaCost { get; set; }

        public CostChangeFrm()
        {
            InitializeComponent();
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(CostTxt.Text, out decimal delta))
            {
                MessageBox.Show("Введите корректное числовое значение!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DeltaCost = delta;
            DialogResult = DialogResult.OK;
        }
    }
}
