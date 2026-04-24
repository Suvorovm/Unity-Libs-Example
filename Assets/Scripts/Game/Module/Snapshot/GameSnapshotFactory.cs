using Auth.Model;
using Auth.Service;
using Auth.Service.Interface;
using CGK.Snapshot.Factory;

namespace Game.Module.Snapshot
{
    public class GameSnapshotFactory : SnapshotFactoryAbstraction
    {
        public GameSnapshotFactory(UserInfoService userInfoHolder)
        {
            _dictionarySnapshot.Add(typeof(UserTokenModel), userInfoHolder);

        }
    }
}