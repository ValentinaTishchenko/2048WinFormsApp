using Newtonsoft.Json;

namespace _2048WinFormsApp
{    
    internal class UsersResultStorage
    {
        private static string fileName = "result.json";

        public static List<User> GetAll()
        {
            if (!FileService.FileExists(fileName))
            {
                return new List<User>();
            }

            var json = FileService.Read(fileName);
            return JsonConvert.DeserializeObject<List<User>>(json);
        }



        public static void Add(User newUser)
        {
            var users= GetAll();
            users.Add(newUser);
            var json = JsonConvert.SerializeObject(users, Formatting.Indented);
            FileService.Replace(fileName, json);

        }
        

    }
}
