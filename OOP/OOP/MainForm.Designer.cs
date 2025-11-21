namespace OOP
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            panel1 = new Panel();
            btnVievProducts = new Button();
            btnAddNewProduct = new Button();
            button3 = new Button();
            button4 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(238, 11);
            label1.Name = "label1";
            label1.Size = new Size(132, 46);
            label1.TabIndex = 0;
            label1.Text = "ShOOP";
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.RosyBrown;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(92, 98);
            panel1.Name = "panel1";
            panel1.Size = new Size(600, 79);
            panel1.TabIndex = 1;
            // 
            // btnVievProducts
            // 
            btnVievProducts.Location = new Point(92, 202);
            btnVievProducts.Name = "btnVievProducts";
            btnVievProducts.Size = new Size(279, 47);
            btnVievProducts.TabIndex = 2;
            btnVievProducts.Text = "Посмотреть все товары";
            btnVievProducts.UseVisualStyleBackColor = true;
            // 
            // btnAddNewProduct
            // 
            btnAddNewProduct.Location = new Point(92, 255);
            btnAddNewProduct.Name = "btnAddNewProduct";
            btnAddNewProduct.Size = new Size(279, 47);
            btnAddNewProduct.TabIndex = 3;
            btnAddNewProduct.Text = "Добавить новый товар";
            btnAddNewProduct.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(413, 202);
            button3.Name = "button3";
            button3.Size = new Size(279, 47);
            button3.TabIndex = 4;
            button3.Text = "Товары в корзине";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(413, 255);
            button4.Name = "button4";
            button4.Size = new Size(279, 47);
            button4.TabIndex = 5;
            button4.Text = "Положить что-нибудь в корзину";
            button4.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(btnAddNewProduct);
            Controls.Add(btnVievProducts);
            Controls.Add(panel1);
            Name = "MainForm";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Button btnVievProducts;
        private Button btnAddNewProduct;
        private Button button3;
        private Button button4;
    }
}
