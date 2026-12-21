namespace Cafe_POS___Receipt_System
{
    partial class OrderForm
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
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            refreshMenuToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            manageMenuToolStripMenuItem = new ToolStripMenuItem();
            salesHistoryToolStripMenuItem = new ToolStripMenuItem();
            item = new Label();
            cmbMenu = new ComboBox();
            label1 = new Label();
            numQty = new NumericUpDown();
            btnAddToOrder = new Button();
            btnRemoveItem = new Button();
            dgvCart = new DataGridView();
            label2 = new Label();
            txtDiscount = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            lblSubtotal = new Label();
            lblDiscount = new Label();
            lblTotal = new Label();
            btnClear = new Button();
            btnCheckout = new Button();
            panel1 = new Panel();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, manageMenuToolStripMenuItem, salesHistoryToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(3, 1, 0, 1);
            menuStrip1.Size = new Size(740, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { refreshMenuToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 22);
            fileToolStripMenuItem.Text = "File";
            // 
            // refreshMenuToolStripMenuItem
            // 
            refreshMenuToolStripMenuItem.Name = "refreshMenuToolStripMenuItem";
            refreshMenuToolStripMenuItem.Size = new Size(147, 22);
            refreshMenuToolStripMenuItem.Text = "Refresh Menu";
            refreshMenuToolStripMenuItem.Click += refreshMenuToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(147, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // manageMenuToolStripMenuItem
            // 
            manageMenuToolStripMenuItem.Name = "manageMenuToolStripMenuItem";
            manageMenuToolStripMenuItem.Size = new Size(96, 22);
            manageMenuToolStripMenuItem.Text = "Manage Menu";
            manageMenuToolStripMenuItem.Click += manageMenuToolStripMenuItem_Click;
            // 
            // salesHistoryToolStripMenuItem
            // 
            salesHistoryToolStripMenuItem.Name = "salesHistoryToolStripMenuItem";
            salesHistoryToolStripMenuItem.Size = new Size(86, 22);
            salesHistoryToolStripMenuItem.Text = "Sales History";
            salesHistoryToolStripMenuItem.Click += salesHistoryToolStripMenuItem_Click;
            // 
            // item
            // 
            item.AutoSize = true;
            item.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            item.Location = new Point(12, 36);
            item.Margin = new Padding(2, 0, 2, 0);
            item.Name = "item";
            item.Size = new Size(41, 21);
            item.TabIndex = 1;
            item.Text = "Item";
            // 
            // cmbMenu
            // 
            cmbMenu.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMenu.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbMenu.FormattingEnabled = true;
            cmbMenu.Location = new Point(61, 32);
            cmbMenu.Margin = new Padding(2, 1, 2, 1);
            cmbMenu.Name = "cmbMenu";
            cmbMenu.Size = new Size(234, 29);
            cmbMenu.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(297, 36);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(38, 21);
            label1.TabIndex = 3;
            label1.Text = "QTY";
            // 
            // numQty
            // 
            numQty.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numQty.Location = new Point(355, 32);
            numQty.Margin = new Padding(2, 1, 2, 1);
            numQty.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQty.Name = "numQty";
            numQty.Size = new Size(129, 29);
            numQty.TabIndex = 4;
            numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddToOrder
            // 
            btnAddToOrder.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddToOrder.Location = new Point(498, 29);
            btnAddToOrder.Margin = new Padding(2, 1, 2, 1);
            btnAddToOrder.Name = "btnAddToOrder";
            btnAddToOrder.Size = new Size(131, 30);
            btnAddToOrder.TabIndex = 5;
            btnAddToOrder.Text = "Add to Order";
            btnAddToOrder.UseVisualStyleBackColor = true;
            btnAddToOrder.Click += btnAddToOrder_Click;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRemoveItem.Location = new Point(639, 29);
            btnRemoveItem.Margin = new Padding(2, 1, 2, 1);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(88, 30);
            btnRemoveItem.TabIndex = 6;
            btnRemoveItem.Text = "Remove";
            btnRemoveItem.UseVisualStyleBackColor = true;
            btnRemoveItem.Click += btnRemoveItem_Click;
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Location = new Point(12, 67);
            dgvCart.Margin = new Padding(2, 1, 2, 1);
            dgvCart.Name = "dgvCart";
            dgvCart.RowHeadersWidth = 82;
            dgvCart.Size = new Size(715, 471);
            dgvCart.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(52, 1);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(98, 21);
            label2.TabIndex = 8;
            label2.Text = "Discount (%)";
            // 
            // txtDiscount
            // 
            txtDiscount.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDiscount.Location = new Point(163, 1);
            txtDiscount.Margin = new Padding(2, 1, 2, 1);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.Size = new Size(155, 29);
            txtDiscount.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(52, 26);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(73, 21);
            label3.TabIndex = 10;
            label3.Text = "Sub Total";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(52, 52);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(71, 21);
            label4.TabIndex = 11;
            label4.Text = "Discount";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(52, 79);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(42, 21);
            label5.TabIndex = 12;
            label5.Text = "Total";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtotal.Location = new Point(136, 26);
            lblSubtotal.Margin = new Padding(2, 0, 2, 0);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(56, 21);
            lblSubtotal.TabIndex = 13;
            lblSubtotal.Text = ": $0.00";
            // 
            // lblDiscount
            // 
            lblDiscount.AutoSize = true;
            lblDiscount.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDiscount.Location = new Point(127, 52);
            lblDiscount.Margin = new Padding(2, 0, 2, 0);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(56, 21);
            lblDiscount.TabIndex = 14;
            lblDiscount.Text = ": $0.00";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(100, 79);
            lblTotal.Margin = new Padding(2, 0, 2, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(56, 21);
            lblTotal.TabIndex = 15;
            lblTotal.Text = ": $0.00";
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(537, 16);
            btnClear.Margin = new Padding(2, 1, 2, 1);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(131, 30);
            btnClear.TabIndex = 16;
            btnClear.Text = "Clear Cart";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnCheckout
            // 
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCheckout.Location = new Point(537, 61);
            btnCheckout.Margin = new Padding(2, 1, 2, 1);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(131, 30);
            btnCheckout.TabIndex = 17;
            btnCheckout.Text = "Checkout";
            btnCheckout.UseVisualStyleBackColor = true;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblTotal);
            panel1.Controls.Add(btnCheckout);
            panel1.Controls.Add(lblDiscount);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(lblSubtotal);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtDiscount);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 549);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(740, 112);
            panel1.TabIndex = 18;
            // 
            // OrderForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(740, 661);
            Controls.Add(panel1);
            Controls.Add(dgvCart);
            Controls.Add(btnRemoveItem);
            Controls.Add(btnAddToOrder);
            Controls.Add(numQty);
            Controls.Add(label1);
            Controls.Add(cmbMenu);
            Controls.Add(item);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2, 1, 2, 1);
            Name = "OrderForm";
            Text = "Order";
            Load += OrderForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem refreshMenuToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem manageMenuToolStripMenuItem;
        private ToolStripMenuItem salesHistoryToolStripMenuItem;
        private Label item;
        private ComboBox cmbMenu;
        private Label label1;
        private NumericUpDown numQty;
        private Button btnAddToOrder;
        private Button btnRemoveItem;
        private DataGridView dgvCart;
        private Label label2;
        private TextBox txtDiscount;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lblSubtotal;
        private Label lblDiscount;
        private Label lblTotal;
        private Button btnClear;
        private Button btnCheckout;
        private Panel panel1;
    }
}
