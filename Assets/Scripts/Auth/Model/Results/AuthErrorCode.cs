namespace Auth.Model.Results
{
    public enum AuthErrorCode
    {
        None = 0,
        ValidationError = 1,
        InnerTokenValidation = 2,
        AccountAlreadyRegistered = 3,
        UnhandledError = 999
    }
}