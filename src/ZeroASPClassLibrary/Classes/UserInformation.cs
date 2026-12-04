namespace ZeroASPClassLibrary.Classes;

public class UserInformation
{
    public long UserId { get; set; }
    public string? UserName { get; set; }


    public UserInformation(long Id , string Name)
    {
        UserId = Id;
        UserName = Name;
    }
}

