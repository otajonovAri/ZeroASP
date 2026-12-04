using ZeroASPClassLibrary.Classes;

namespace ZeroASPConsole;

public class Program
{
    static void Main(string[] args)
    {
        var userAge = (long)21;
        var userName = "John Doe";
        var userInformation = new UserInformation(userAge, userName);


        Console.WriteLine($"{userInformation.UserId} - {userInformation.UserName}");
    }
}
