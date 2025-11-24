namespace _2048WinFormsApp
{
    public partial class UsersResultForm : Form
    {
        private int? filterMapSize = null;
        public void SetMapSize(int mapSize)
        {
            filterMapSize = mapSize;
        }
        public UsersResultForm()
        {
            InitializeComponent();
        }

        private void UsersResultForm_Load(object sender, EventArgs e)
        {
            List<User> users;

            if (filterMapSize.HasValue)
            {
                users = GetResultsForSize(filterMapSize.Value);
                this.Text = $"Результаты - поле {filterMapSize.Value}x{filterMapSize.Value}";

            }
            else
            {
                users = UsersResultStorage.GetAll();
                this.Text = "Все результаты";
            }

            foreach (var user in users)
            {
                resultsdataGridView.Rows.Add(user.Name, user.CurrentAccount);
            }
        }
        public static List<User> GetResultsForSize(int mapSize)
        {
            var users = UsersResultStorage.GetAll();
            return users?
                .Where(user => user.MapSize == mapSize)
                .OrderByDescending(user => user.CurrentAccount)
                .ToList() ?? new List<User>();
        }
    }
}


