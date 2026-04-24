using System;
using Auth.Model;

namespace Game.Module.Snapshot
{
    [Serializable]
    public class GameSnapshot
    {
        public UserTokenModel UserTokenModel = new UserTokenModel();
    }
}