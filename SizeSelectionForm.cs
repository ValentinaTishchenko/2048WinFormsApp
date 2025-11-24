
namespace _2048WinFormsApp
{
    public partial class SizeSelectionForm : Form
    {
        public int SelectedSize { get; private set; } = 4;
        public SizeSelectionForm()
        {
            InitializeComponent();
        }

        private void SizeSelectionForm_Load(object sender, EventArgs e)
        {
            sizeComboBox.Items.AddRange(new object[] { "4x4", "5x5", "6x6", "7x7"});
            sizeComboBox.SelectedIndex = 0;
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            SelectedSize = int.Parse(sizeComboBox.Text[0].ToString());
            DialogResult = DialogResult.OK;
            Close();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
