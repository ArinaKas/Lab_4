using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP
{
    public partial class AddProduct : Form
    {
        private TextBox txtProductName;
        private TextBox txtProductPrice;
        private TextBox txtProductCategory;
        public AddProduct()
        {
            InitializeComponent();

            btnSubmit.Click += BtnSubmit_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void BtnSubmit_Click(object? sender, EventArgs e)
        {
            if (ValidateInput())
            {
                Product newProduct = new Product
                {
                    Name = txtProductName.Text.Trim(),
                    Category = txtProductCategory.Text.Trim(),
                    Price = decimal.Parse(txtProductPrice.Text)
                };

                MainForm.Products.Add(newProduct);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Введите название товара!", "Ошибка");
                return false;
            }

            if (!decimal.TryParse(txtProductPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену!", "Ошибка");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtProductCategory.Text))
            {
                MessageBox.Show("Введите категорию товара!", "Ошибка");
                return false;
            }
        return true;
        }

        private void InitializeComponent()
        {
            txtProductName = new TextBox();
            txtProductPrice = new TextBox();
            txtProductCategory = new TextBox();
            btnSubmit = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(12, 37);
            txtProductName.Name = "txtProductName";
            txtProductName.PlaceholderText = "Название товара";
            txtProductName.Size = new Size(300, 27);
            txtProductName.TabIndex = 0;
            // 
            // txtProductPrice
            // 
            txtProductPrice.Location = new Point(12, 75);
            txtProductPrice.Name = "txtProductPrice";
            txtProductPrice.PlaceholderText = "Цена товара";
            txtProductPrice.Size = new Size(300, 27);
            txtProductPrice.TabIndex = 2;
            // 
            // txtProductCategory
            // 
            txtProductCategory.Location = new Point(12, 108);
            txtProductCategory.Name = "txtProductCategory";
            txtProductCategory.PlaceholderText = "Категория товара";
            txtProductCategory.Size = new Size(300, 27);
            txtProductCategory.TabIndex = 1;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(12, 182);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(120, 35);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Добавить";
            btnSubmit.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(151, 182);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 35);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // AddProduct
            // 
            ClientSize = new Size(532, 368);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmit);
            Controls.Add(txtProductPrice);
            Controls.Add(txtProductCategory);
            Controls.Add(txtProductName);
            Name = "AddProduct";
            Text = "Добавление товара";
            ResumeLayout(false);
            PerformLayout();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
