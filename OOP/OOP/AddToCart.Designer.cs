namespace OOP
{
    partial class AddToCart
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
            checkedListBox = new CheckedListBox();
            btnAddToCart = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // checkedListBox
            // 
            checkedListBox.FormattingEnabled = true;
            checkedListBox.Location = new Point(12, 12);
            checkedListBox.Name = "checkedListBox";
            checkedListBox.Size = new Size(400, 290);
            checkedListBox.TabIndex = 0;
            checkedListBox.SelectedIndexChanged += checkedListBox_SelectedIndexChanged;
            // 
            // btnAddToCart
            // 
            btnAddToCart.Location = new Point(12, 320);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(179, 35);
            btnAddToCart.TabIndex = 1;
            btnAddToCart.Text = "Добавить в корзину";
            btnAddToCart.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(197, 320);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 35);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // AddToCart
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(424, 370);
            Controls.Add(btnCancel);
            Controls.Add(btnAddToCart);
            Controls.Add(checkedListBox);
            Name = "AddToCart";
            Text = "Добавить товары в корзину";
            ResumeLayout(false);
        }

        #endregion

        private CheckedListBox checkedListBox;
        private Button btnAddToCart;
        private Button btnCancel;
    }
}