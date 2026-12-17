using System;
using System.Drawing;
using System.IO;
using System.Linq;

namespace BeautyShopApp
{
    public class NewProduct
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }
        public string Manufacturer { get; set; }
        public int DopProducts { get; set; }
        public decimal SummaSale { get; set; }
        public Image Picture { get; set; }
        public bool IsActive { get; set; }

        public NewProduct()
        {
        }

        public NewProduct(Product prd)
        {
            ID = prd.ID;
            Title = prd.Title;
            Description = prd.Description;
            DopProducts = prd.Product1.Count;

            if (prd.ManufacturerID.HasValue)
            {
                Manufacturer = prd.Manufacturer.Name;
            }
            else
            {
                Manufacturer = "";
            }

            Cost = prd.Cost;

            if (!string.IsNullOrWhiteSpace(prd.MainImagePath) && File.Exists(prd.MainImagePath.Trim()))
            {
                Picture = Image.FromFile(prd.MainImagePath.Trim());
            }
            else
            {
                Picture = Properties.Resources.beauty_logo;
            }

            DateTime today = DateTime.Today;
            DateTime date1 = today.AddDays(-30);

            int nSale = prd.ProductSales
                .Where(s => s.SaleDate > date1 && s.SaleDate <= DateTime.Now)
                .Sum(x => (int?)x.Quantity) ?? 0;

            SummaSale = nSale * prd.Cost;
            IsActive = prd.IsActive;
        }
    }
}
