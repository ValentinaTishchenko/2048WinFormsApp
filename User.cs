namespace _2048WinFormsApp
{
    public class User
    {
        public string Name { get; set; } = "Анонимный игрок";
        public int CurrentAccount { get; set; }
        public int MapSize { get; set; }
        public User(string name, int mapSize = 4)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                Name = name.Trim();
                CurrentAccount = 0;
                MapSize = mapSize;
            }
           
        }
        public User() { }   
       

    }
}
