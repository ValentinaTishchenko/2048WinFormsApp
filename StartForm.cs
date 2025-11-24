
namespace _2048WinFormsApp
{
    public partial class StartForm : Form
    {
        public string userName { get; private set; }
        public StartForm()
        {
            InitializeComponent();
        }

        private void StartForm_Load(object sender, EventArgs e)
        {
            userNameTextBox.Focus();
        }


        private void okButton_Click(object sender, EventArgs e)
        {
            var inputName = userNameTextBox.Text;
            userName = inputName;
            DialogResult = DialogResult.OK;
            Close();

        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void userNameTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                okButton_Click(sender, e);
            }
        }
        
    }
}

