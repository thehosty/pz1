using MyConsoleApp.Models;

namespace MyConsoleApp.Services
{
    public class UserService
    {
        private List<User> users = new List<User>();

        public void AddUser(User user)
        {
            users.Add(user);
        }

        public List<User> GetAllUsers()
        {
            return users;
        }

        public User FindUserById(int id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }
    }
}

