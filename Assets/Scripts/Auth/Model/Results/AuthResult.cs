namespace Auth.Model.Results
{
    public class AuthResult
    {
        
        public UserModel? User { get; init; }
        public bool IsNewUser { get; init; }
        public AuthErrorCode Error { get; init; }
        public bool IsSuccess => Error == AuthErrorCode.None;
        public AuthResult(UserModel? user, bool isNewUser, AuthErrorCode error)
        {
            User = user;
            IsNewUser = isNewUser;
            Error = error;
        }
    }
}