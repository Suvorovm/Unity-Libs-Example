using Auth.Encryption.Interface;
using Auth.Model;
using Auth.Service.Interface;
using CGK.Snapshot.Model;
using CGK.Snapshot.Service;

namespace Auth.Service
{
    public class UserInfoService : IUserInfoHolder, ISnapshotService
    {
        protected readonly ITokenEncryptor _tokenEncryptor;
        protected UserTokenModel? _userTokenModel;
        protected UserModel? _userModel;

        public UserInfoService(ITokenEncryptor tokenEncryptor)
        {
            _tokenEncryptor = tokenEncryptor;
        }
        public UserModel GetUserModel()
        {
            if (_userModel == null)
            {
                throw new AuthException.AuthException("User hasn't finished auth");
            }

            return _userModel;
        }
        public bool HasInfo()
        {
            return _userModel != null;
        }
        public void SetUserModel(UserModel userModel)
        {
            _userModel = userModel;
        }
        public void SetRefreshToken(string refreshToken)
        {
            _userTokenModel = new UserTokenModel();
            _userTokenModel.EncryptedToken = _tokenEncryptor.Encrypt(refreshToken);
        }
        public string GetRefreshToken()
        {
            if (_userTokenModel == null || _userTokenModel.EncryptedToken == null ||
                !_tokenEncryptor.TryDecrypt(_userTokenModel.EncryptedToken, out string refreshToken))
            {
                throw new AuthException.AuthException("User hasn't finished auth");
            }

            return refreshToken;
        }
        public bool HasCredentials()
        {
            return _userTokenModel != null && _userTokenModel.EncryptedToken != null;
        }
        public void ClearInfo()
        {
            _userTokenModel = null;
            _userModel = null;
        }
        public ISnapshotModel CreateSnapshotModel()
        {
            return _userTokenModel;
        }
        public void LoadSnapshotModel(ISnapshotModel snapshotModel)
        {
            _userTokenModel = (UserTokenModel) snapshotModel;
        }
    }
}