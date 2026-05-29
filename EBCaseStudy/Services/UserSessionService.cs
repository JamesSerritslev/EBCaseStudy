namespace EBCaseStudy.Services;

public class UserSessionService(IHttpContextAccessor httpContextAccessor)
{
    private const string UserNameKey = "UserName";
    private const string DefaultUserName = "Procurement User";

    public string GetUserName()
    {
        var session = httpContextAccessor.HttpContext?.Session;
        var name = session?.GetString(UserNameKey);
        return string.IsNullOrWhiteSpace(name) ? DefaultUserName : name;
    }

    public void SetUserName(string name)
    {
        var session = httpContextAccessor.HttpContext?.Session;
        session?.SetString(UserNameKey, name.Trim());
    }
}
