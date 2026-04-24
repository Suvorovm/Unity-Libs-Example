namespace Auth.Model.Results
{
    public record LoginResult(LoginErrorCodes LoginErrorCodes, UserModel? UserModel, string? RefreshToken);
}