// PORTED_CLASS: Assets.Core.Game.Battle.PlayerNotificationContorller
using Assets.Core.Any.NotifyHud;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;

namespace Assets.Core.Game.Battle
{
    public class PlayerNotificationContorller
    {
        private readonly GameManager _manager;
        private readonly BattleUiController _battleUiController;
        private ISoundUnit _curSound;

        // PORTED_RVA: 0x4a42070
        public PlayerNotificationContorller(GameManager manager, BattleUiController battleUiController)
        {
            _manager = manager;
            _battleUiController = battleUiController;
        }

        // PORTED_RVA: 0x4a420b4
        public void Init()
        {
            _manager.Player.ShowNotification += OnShowNotification;
        }

        // PORTED_RVA: 0x4a42150
        private void OnShowNotification(Notify notify, string audio)
        {
            _battleUiController.FollowNotify(notify, true);
            if (!string.IsNullOrEmpty(audio))
            {
                _curSound = _manager.SoundManager.PlaySound(audio);
            }
        }

        // PORTED_RVA: 0x4a421dc
        public void Dispose()
        {
            _curSound?.Stop();
            _manager.Player.ShowNotification -= OnShowNotification;
        }
    }
}
