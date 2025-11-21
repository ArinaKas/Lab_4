namespace OOP
{
    public partial class MainForm : Form
    {
        public static List<Product> Products = new List<Product>();
        public static List<CartItem> Cart = new List<CartItem>();
        public MainForm()
        {
            InitializeComponent();

            btnVievProducts.Click += BtnVievProducts_Click;
            btnAddNewProduct.Click += BtnAddNewProduct_Click;

            button3.Click += BtnViewCart_Click;        // "Товары в корзине"
            button4.Click += BtnAddToCart_Click;

        }

        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Добро пожаловать в ShOOP!");
        }

        private void BtnVievProducts_Click(object sender, EventArgs e)
        {
            if (Products.Count == 0)
            {
                MessageBox.Show("Нет добавленных товаров!", "Информация");
                return;
            }

            string productsInfo = "Добавленные товары:\n\n";
            foreach (var product in Products)
            {
                productsInfo += $"{product.Name} - {product.Price:C} ({product.Category})\n";
            }

            MessageBox.Show(productsInfo, "Список товаров");
        }

        private void BtnAddNewProduct_Click(object sender, EventArgs e)
        {
            AddProduct addproductForm = new AddProduct();

            if (addproductForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Товар успешно добавлен!", "Успех");
            }
        }
        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            if (Products.Count == 0)
            {
                MessageBox.Show("Нет товаров для добавления в корзину!", "Информация");
                return;
            }

            AddToCart addToCartForm = new AddToCart();
            addToCartForm.ShowDialog();
        }

        // Обработчик для кнопки "Товары в корзине"
        private void BtnViewCart_Click(object sender, EventArgs e)
        {
            ViewCart viewCartForm = new ViewCart();
            viewCartForm.ShowDialog();
        }
    }
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }

    public class CartItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; } = 1;
        public decimal TotalPrice => Product.Price * Quantity;
    }
}
