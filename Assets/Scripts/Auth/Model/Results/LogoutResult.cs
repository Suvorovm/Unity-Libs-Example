namespace Auth.Model.Results
{
    public enum LogoutResult
    {
        Success,
        NoLogged = 0,
        ServerError = 1,
        NoUser = 2,
        ValidationError = 3,
        UnHandle = 999
    }
}