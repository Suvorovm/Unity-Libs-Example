namespace Auth.Model.Results
{
    public record RegistrationResult(RegistrationErrorCodes RegistrationErrorCodes, UserModel? UserModel, string? RefreshToken);
}