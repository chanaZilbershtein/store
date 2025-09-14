namespace UI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void backgroundWorker1_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {

        }

        private void Customer_Click(object sender, EventArgs e)
        {
            Customer newForm = new Customer();
            newForm.Show();
        }

        private void Manager_Click(object sender, EventArgs e)
        {
            UI.Manager newForm = new UI.Manager();
            newForm.Show();
        }
    }
}