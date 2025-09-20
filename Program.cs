using MyConsoleApp.Models;
using MyConsoleApp.Services;
using MyConsoleApp.Utils;

class Program
{
    static void Main(string[] args)
    {
        Logger.LogInfo("Приложение запущено");

        var userService = new UserService();

        var user1 = new User(1, "Иван Иванов", "ivan@example.com");
        var user2 = new User(2, "Петр Петров", "petr@example.com");

        userService.AddUser(user1);
        userService.AddUser(user2);

        Logger.LogInfo($"Добавлено {userService.GetAllUsers().Count} пользователей");

        Console.WriteLine("Список пользователей:");
        foreach (var user in userService.GetAllUsers())
        {
            Console.WriteLine(user.ToString());
        }

        Logger.LogInfo("Приложение завершено");
    }
}

