using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FinancialCrm.Models;

namespace FinancialCrm
{
    public partial class FrmCategories : Form
    {
        public FrmCategories()
        {
            InitializeComponent();
        }
        FinancialCrmDbEntities db = new FinancialCrmDbEntities();
        private void btnList_Click(object sender, EventArgs e)
        {
            var values = db.Categories.ToList();
            dvgCategories.DataSource = values;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Categories category = new Categories();

            category.CategoryName = txtCategoryName.Text;

            db.Categories.Add(category);
            db.SaveChanges();

            MessageBox.Show("Kategori başarıyla eklendi!");

            var values = db.Categories.ToList();
            dvgCategories.DataSource = values;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtCategoryId.Text);

            var removedValue = db.Categories.Find(id);

            db.Categories.Remove(removedValue);
            db.SaveChanges();

            MessageBox.Show("Kategori başarıyla silindi!");

            var values = db.Categories.ToList();
            dvgCategories.DataSource = values;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtCategoryId.Text);

            var updatedValue = db.Categories.Find(id);

            updatedValue.CategoryName = txtCategoryName.Text;

            db.SaveChanges();

            MessageBox.Show("Kategori başarıyla güncellendi!");

            var values = db.Categories.ToList();
            dvgCategories.DataSource = values;
        }
    }
}
