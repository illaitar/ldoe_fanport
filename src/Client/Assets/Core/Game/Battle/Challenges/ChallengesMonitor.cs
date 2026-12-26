// PORTED_CLASS: Assets.Core.Game.Battle.Challenges.ChallengesMonitor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.NotifyHud;
using Assets.Core.Manager;
using I2.Loc;

namespace Assets.Core.Game.Battle.Challenges
{
    public class ChallengesMonitor
    {
        private double _lastTs;
        private readonly GameManager _manager;
        private readonly BattleUiController _battleUiController;

        // PORTED_RVA: 0x4be4688
        public ChallengesMonitor(GameManager manager, BattleUiController battleUiController)
        {
            _manager = manager;
            _battleUiController = battleUiController;
            Attach();
        }

        // PORTED_RVA: 0x4be4778
        private void OnChallengePlayerPlaceDown(string name)
        {
            if (_manager.TsNow.Now < _lastTs)
            {
                return;
            }
            _lastTs = _manager.TsNow.Now + 300.0;
            string text = string.Format(LocalizationManager.GetTermTranslation("notification_down_in_top_text"), name);
            _battleUiController.FollowNotify(text, NotifyHudType.Bad);
        }

        // PORTED_RVA: 0x4be46d4
        private void Attach()
        {
            _manager.Player.SingleChallenges.Challenge.PlayerPlaceDown += OnChallengePlayerPlaceDown;
        }

        // PORTED_RVA: 0x4be4978
        private void Detach()
        {
            _manager.Player.SingleChallenges.Challenge.PlayerPlaceDown -= OnChallengePlayerPlaceDown;
        }

        // PORTED_RVA: 0x4be4a1c
        public void Dispose()
        {
            Detach();
        }
    }
}
