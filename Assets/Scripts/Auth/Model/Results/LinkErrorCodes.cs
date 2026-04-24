namespace Auth.Model.Results
{
    public enum LinkErrorCodes
    {
        None = 0,
        AlreadyLinked = 1,
        LinkValidation = 2,
        NoRequiredUser = 3,
        UnhandledError = 999
    }
}