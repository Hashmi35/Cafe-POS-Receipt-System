using Cafe_POS___Receipt_System.Models;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using MenuItem = Cafe_POS___Receipt_System.Models.MenuItem;

namespace Cafe_POS___Receipt_System
{
    public partial class OrderForm : Form
    {
        private readonly BindingList<OrderItem> cart = new BindingList<OrderItem>();
        private readonly string csvFolder;
        private readonly string menuFilePath;
        private readonly string salesFilePath;

        public OrderForm()
        {
            InitializeComponent();

            csvFolder = FindCsvFolder();
            menuFilePath = Path.Combine(csvFolder, "menu.csv");
            salesFilePath = Path.Combine(csvFolder, "sales.csv");

            SetupCartGrid();
            EnsureCsvFilesExist();
            LoadMenuFromCsv();
            UpdateTotals();
        }

        // ---------------- SETUP & CSV LOADING ----------------

        private string FindCsvFolder()
        {
            DirectoryInfo? dir = new DirectoryInfo(AppContext.BaseDirectory);

            // Walk upward from bin/Debug/netX.0-windows to find your shared "csv" folder
            while (dir != null)
            {
                string candidate = Path.Combine(dir.FullName, "csv");
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }
                dir = dir.Parent;
            }

            // Fallback: create a "csv" folder next to the .exe if one isn't found
            string fallback = Path.Combine(AppContext.BaseDirectory, "csv");
            Directory.CreateDirectory(fallback);
            return fallback;
        }

        private void EnsureCsvFilesExist()
        {
            if (!File.Exists(menuFilePath) || new FileInfo(menuFilePath).Length == 0)
            {
                File.WriteAllLines(menuFilePath, new[]
                {
                    "Id,ItemName,Category,Price",
                    "1,Iced Latte,Coffee,2.50",
                    "2,Americano,Coffee,2.00",
                    "3,Matcha Latte,Tea,3.00",
                    "4,Croissant,Bakery,1.75"
                });
            }

            if (!File.Exists(salesFilePath) || new FileInfo(salesFilePath).Length == 0)
            {
                File.WriteAllLines(salesFilePath, new[]
                {
                    "ReceiptNo,Date,ItemsCount,Subtotal,Discount,Total"
                });
            }
        }

        private void SetupCartGrid()
        {
            var usdStyle = new DataGridViewCellStyle
            {
                Format = "$0.00",
                FormatProvider = CultureInfo.InvariantCulture
            };

            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Item",
                DataPropertyName = "ItemName"
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Qty",
                DataPropertyName = "Qty"
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Unit Price",
                DataPropertyName = "UnitPrice",
                DefaultCellStyle = usdStyle
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Line Total",
                DataPropertyName = "LineTotal",
                DefaultCellStyle = usdStyle
            });

            dgvCart.DataSource = cart;
        }

        private void LoadMenuFromCsv()
        {
            cmbMenu.Items.Clear();

            if (!File.Exists(menuFilePath)) return;

            string[] lines = File.ReadAllLines(menuFilePath);

            // Start at index 1 to skip the header row
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] parts = lines[i].Split(',');
                if (parts.Length < 4) continue;

                if (int.TryParse(parts[0].Trim(), out int id) &&
                    decimal.TryParse(parts[3].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
                {
                    cmbMenu.Items.Add(new MenuItem
                    {
                        Id = id,
                        ItemName = parts[1].Trim(),
                        Category = parts[2].Trim(),
                        Price = price
                    });
                }
            }

            if (cmbMenu.Items.Count > 0)
            {
                cmbMenu.SelectedIndex = 0;
            }
        }

        // ---------------- CART & TOTALS LOGIC ----------------

        private void btnAddToOrder_Click(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedItem is not MenuItem selected)
            {
                MessageBox.Show("Please select a menu item first.");
                return;
            }

            int qty = (int)numQty.Value;

            OrderItem? existing = cart.FirstOrDefault(
                item => item.ItemName.Equals(selected.ItemName, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                existing.Qty += qty;
                cart.ResetBindings();
            }
            else
            {
                cart.Add(new OrderItem
                {
                    ItemName = selected.ItemName,
                    Qty = qty,
                    UnitPrice = selected.Price
                });
            }

            numQty.Value = 1;
            UpdateTotals();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is OrderItem selectedItem)
            {
                cart.Remove(selectedItem);
                UpdateTotals();
            }
            else
            {
                MessageBox.Show("Select a row in the cart to remove.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetOrder();
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            UpdateTotals();
        }

        private (decimal Subtotal, decimal Discount, decimal Total) CalculateTotals()
        {
            decimal subtotal = cart.Sum(item => item.LineTotal);

            decimal discountPercent = 0m;
            if (decimal.TryParse(txtDiscount.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal parsed))
            {
                discountPercent = Math.Clamp(parsed, 0m, 100m);
            }

            decimal discountAmount = Math.Round(subtotal * (discountPercent / 100m), 2, MidpointRounding.AwayFromZero);
            decimal total = subtotal - discountAmount;

            return (subtotal, discountAmount, total);
        }

        private void UpdateTotals()
        {
            var totals = CalculateTotals();

            lblSubtotal.Text = FormatUsd(totals.Subtotal);
            lblDiscount.Text = FormatUsd(totals.Discount);
            lblTotal.Text = FormatUsd(totals.Total);
        }

        private string FormatUsd(decimal amount)
        {
            return "$" + amount.ToString("F2", CultureInfo.InvariantCulture);
        }

        private void ResetOrder()
        {
            cart.Clear();
            txtDiscount.Text = "0";
            numQty.Value = 1;
            UpdateTotals();
        }

        // ---------------- CHECKOUT & SAVE SALE ----------------

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Your cart is empty!");
                return;
            }

            string discountText = txtDiscount.Text.Trim();
            if (!string.IsNullOrEmpty(discountText))
            {
                if (!decimal.TryParse(discountText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal discountVal) ||
                    discountVal < 0 || discountVal > 100)
                {
                    MessageBox.Show("Discount must be a number between 0 and 100.");
                    txtDiscount.Focus();
                    return;
                }
            }

            var totals = CalculateTotals();
            int itemsCount = cart.Sum(item => item.Qty);
            string receiptNo = "ORD-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);

            SaveSaleToCsv(receiptNo, itemsCount, totals.Subtotal, totals.Discount, totals.Total);

            MessageBox.Show(
                $"Order saved!\n\nReceipt: {receiptNo}\nItems: {itemsCount}\nTotal: {FormatUsd(totals.Total)}",
                "Checkout Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Uncomment once Person B finishes ReceiptForm.cs:
            // using (ReceiptForm receiptForm = new ReceiptForm(
            //     receiptNo, cart.ToList(), totals.Subtotal, totals.Discount, totals.Total))
            // {
            //     receiptForm.ShowDialog();
            // }

            ResetOrder();
        }

        private void SaveSaleToCsv(string receiptNo, int itemsCount, decimal subtotal, decimal discount, decimal total)
        {
            bool writeHeader = !File.Exists(salesFilePath) || new FileInfo(salesFilePath).Length == 0;
            bool needsNewLine = !writeHeader && !File.ReadAllText(salesFilePath).EndsWith('\n');

            using (StreamWriter writer = new StreamWriter(salesFilePath, append: true))
            {
                if (writeHeader)
                {
                    writer.WriteLine("ReceiptNo,Date,ItemsCount,Subtotal,Discount,Total");
                }
                else if (needsNewLine)
                {
                    writer.WriteLine(); // Move onto a fresh line if the file didn't end with one
                }

                string line = string.Join(",",
                    receiptNo,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                    itemsCount,
                    subtotal.ToString("F2", CultureInfo.InvariantCulture),
                    discount.ToString("F2", CultureInfo.InvariantCulture),
                    total.ToString("F2", CultureInfo.InvariantCulture));

                writer.WriteLine(line);
            }
        }

        // ---------------- MENUSTRIP ITEMS ----------------

        private void refreshMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadMenuFromCsv();
            MessageBox.Show("Menu refreshed!");
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void manageMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Menu Manager will open here once Person B merges it.");

            // Uncomment after Person B pushes MenuManagerForm.cs:
            // using (MenuManagerForm menuForm = new MenuManagerForm())
            // {
            //     menuForm.ShowDialog();
            //     LoadMenuFromCsv(); // Refresh dropdown after any menu edits
            // }
        }

        private void salesHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sales History will open here once Person B merges it.");

            // Uncomment after Person B pushes SalesHistoryForm.cs:
            // using (SalesHistoryForm historyForm = new SalesHistoryForm())
            // {
            //     historyForm.ShowDialog();
            // }
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {

        }
    }
}