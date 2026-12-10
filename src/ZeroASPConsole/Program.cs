using ZeroASPClassLibrary.Classes;

namespace ZeroASPConsole;

public class Program
{
    static void Main(string[] args)
    {
        int x = int.MinValue + 1;

        Console.WriteLine(int.MaxValue);
        Console.WriteLine(int.MinValue);
        Console.WriteLine(x);

    }

    public static string ageReturn(int level)
    {
        if (level == 1) return "yest it's upper level person";

        return "it's not ";
    }
}
