using ZeroASPClassLibrary.Classes;

namespace ZeroASPConsole;

public class Program
{
    static void Main(string[] args)
    {
        var userInformation = new UserInformation();
        userInformation.UserId = 1;

        Console.WriteLine(userInformation.UserId.ToString());
    }
}
