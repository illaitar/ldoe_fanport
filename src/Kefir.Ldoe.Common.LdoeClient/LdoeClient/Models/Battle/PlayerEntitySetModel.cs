// PORTED_CLASS: LdoeClient.Models.Battle.PlayerEntitySetModel
using LdoeClient.Models.Chat;
using LdoeClient.Utils;

namespace LdoeClient.Models.Battle
{
    public class PlayerEntitySetModel
    {
        private readonly IUserModel _userModel;
        private readonly IBattleModel _battleModel;
        private readonly IEntitiesModel _entitiesModel;
        private readonly IChatsModel _chatsModel;
        private bool _lastInBattleState;

        // PORTED_RVA: 0x8a1590c
        public PlayerEntitySetModel(
            IUserModel userModel,
            IBattleModel battleModel,
            IEntitiesModel entitiesModel,
            IChatsModel chatsModel)
        {
            _userModel = userModel;
            _battleModel = battleModel;
            _entitiesModel = entitiesModel;
            _chatsModel = chatsModel;
        }

        // PORTED_RVA: 0x8a15980
        private void OnPlayerIndexChange()
        {
            if (_lastInBattleState == _battleModel.InBattle)
            {
                return;
            }

            _lastInBattleState = _battleModel.InBattle;
            string key = _userModel.Index.ToString();
            _entitiesModel.SetPlayerEntityKey(key, _battleModel.InBattle);
            _chatsModel.GetLocalChat().SetPlayerEntityKey(key);
            ClientLogger.LogFormat(LogChannel.SYNC_BATTLE_CONNECTION, "Set player entity key: {0} InBattle: {1}", key, _battleModel.InBattle);
        }

        // PORTED_RVA: 0x8a15dfc
        public void AddListener()
        {
            _userModel.IndexChanged += OnPlayerIndexChange;
        }

        // PORTED_RVA: 0x8a15ef0
        public void RemoveListener()
        {
            _userModel.IndexChanged -= OnPlayerIndexChange;
        }
    }
}
