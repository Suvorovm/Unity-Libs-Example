using Auth.Model;

namespace Auth.Service.Interface
{
    public interface IUserInfoHolder
    {
        UserModel GetUserModel();
        bool HasInfo();
        void SetUserModel(UserModel userModel);
        void SetRefreshToken(string refreshToken);
        string GetRefreshToken();
        bool HasCredentials();

        void ClearInfo();
    }
}