
namespace _2048WinFormsApp
{
    public partial class RulesForm : Form
    {
        public RulesForm()
        {
            InitializeComponent();
        }

        private void PlayButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void RulesForm_Load(object sender, EventArgs e)
        {
            string rulesText = Properties.Resources.GameRules;

            rulesTextBox.Text = rulesText;
            playButton.Focus();

        }
    }
}
