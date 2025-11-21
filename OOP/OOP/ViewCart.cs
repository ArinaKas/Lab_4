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
    public partial class ViewCart : Form
    {
        public ViewCart()
        {
            InitializeComponent();

            // Подключите обработчики событий для кнопок
            button1.Click += BtnClose_Click;
            button2.Click += BtnClearCart_Click;

            // Загрузите данные при открытии формы
            LoadCartItems();
            UpdateTotal();
        }

        private void LoadCartItems()
        {
            listBoxCart.Items.Clear();

            if (MainForm.Cart.Count == 0)
            {
                listBoxCart.Items.Add("Корзина пуста");
                return;
            }

            foreach (var cartItem in MainForm.Cart)
            {
                listBoxCart.Items.Add($"{cartItem.Product.Name} - {cartItem.Product.Price:C} x {cartItem.Quantity} = {cartItem.TotalPrice:C}");
            }
        }

        private void UpdateTotal()
        {
            decimal total = MainForm.Cart.Sum(item => item.TotalPrice);
            lblTotal.Text = $"Итого: {total:C}";
        }

        private void BtnClearCart_Click(object sender, EventArgs e)
        {
            if (MainForm.Cart.Count == 0)
            {
                MessageBox.Show("Корзина уже пуста!", "Информация");
                return;
            }

            if (MessageBox.Show("Очистить всю корзину?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                MainForm.Cart.Clear();
                LoadCartItems();
                UpdateTotal();
                MessageBox.Show("Корзина очищена!", "Успех");
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}