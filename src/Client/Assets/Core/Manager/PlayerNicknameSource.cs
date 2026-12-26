using Client.Auth.KefirId;

namespace Assets.Core.Manager
{
    public sealed class PlayerNicknameSource : IKefirIdNicknameSource
    {
        private readonly GameManager _manager;

        public string Nickname => _manager.Player?.Name;

        public PlayerNicknameSource(GameManager manager)
        {
            _manager = manager;
        }
    }
}
