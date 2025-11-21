namespace OOP
{
    partial class ViewCart
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBoxCart = new ListBox();
            button1 = new Button();
            button2 = new Button();
            lblTotal = new Label();
            SuspendLayout();
            // 
            // listBoxCart
            // 
            listBoxCart.FormattingEnabled = true;
            listBoxCart.Location = new Point(12, 12);
            listBoxCart.Name = "listBoxCart";
            listBoxCart.Size = new Size(450, 290);
            listBoxCart.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(180, 360);
            button1.Name = "button1";
            button1.Size = new Size(150, 35);
            button1.TabIndex = 1;
            button1.Text = "Закрыть";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(12, 360);
            button2.Name = "button2";
            button2.Size = new Size(150, 35);
            button2.TabIndex = 2;
            button2.Text = "Очистить корзину";
            button2.UseVisualStyleBackColor = true;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTotal.Location = new Point(12, 320);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(65, 28);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "Итого:";
            // 
            // ViewCart
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(474, 410);
            Controls.Add(lblTotal);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(listBoxCart);
            Name = "ViewCart";
            Text = "Корзина покупок";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxCart;
        private Button button1;
        private Button button2;
        private Label lblTotal;
    }
}