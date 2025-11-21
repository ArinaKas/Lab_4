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
    public partial class AddToCart : Form  // Оставляем AddToCart
    {
        public AddToCart()
        {
            InitializeComponent();

            // Подключите обработчики событий
            btnAddToCart.Click += BtnAddToCart_Click;
            btnCancel.Click += BtnCancel_Click;

            // Загрузите товары при открытии формы
            LoadProducts();
        }

        private void LoadProducts()
        {
            checkedListBox.Items.Clear();

            foreach (var product in MainForm.Products)
            {
                checkedListBox.Items.Add($"{product.Name} - {product.Price:C} ({product.Category})", false);
            }
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            if (checkedListBox.CheckedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один товар!", "Внимание");
                return;
            }

            AddSelectedItemsToCart();
            MessageBox.Show($"Добавлено {checkedListBox.CheckedItems.Count} товаров в корзину!", "Успех");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void AddSelectedItemsToCart()
        {
            for (int i = 0; i < checkedListBox.Items.Count; i++)
            {
                if (checkedListBox.GetItemChecked(i))
                {
                    var selectedProduct = MainForm.Products[i];

                    // Проверяем, есть ли товар уже в корзине
                    var existingItem = MainForm.Cart.FirstOrDefault(item => item.Product.Name == selectedProduct.Name);

                    if (existingItem != null)
                    {
                        // Увеличиваем количество, если товар уже в корзине
                        existingItem.Quantity++;
                    }
                    else
                    {
                        // Добавляем новый товар в корзину
                        MainForm.Cart.Add(new CartItem { Product = selectedProduct });
                    }
                }
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void checkedListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}