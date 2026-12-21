namespace Cafe_POS___Receipt_System
{
    public partial class OrderForm : Form
    {
        public OrderForm()
        {
            InitializeComponent();
        }

        private void refreshMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Uncomment once we add LoadMenuFromCsv():
            // LoadMenuFromCsv();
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
