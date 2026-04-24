using System;
using CGK.Snapshot.Model;

namespace Auth.Model
{
    [Serializable]
    public class UserTokenModel : ISnapshotModel
    {
        public int SnapshotVersion;
        public string? EncryptedToken;
        public int GetSnapshotVersion()
        {
            return SnapshotVersion;
        }
    }
}