// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial.TutorialNotifObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial
{
    public class TutorialNotifObserver
    {
        protected readonly global::Assets.Core.Manager.GameManager _manager;
        protected readonly global::Assets.Core.Game.Battle.BattleController _controller;
        protected readonly global::Assets.Core.Game.Battle.Character.CharacterController _characterController;
        protected readonly global::Assets.Core.Models.Users.Player _player;
        protected readonly float _duration;
        protected global::System.Collections.Generic.List<string> _speechItems;
        private readonly string _boolFlagId;
        private global::Assets.Core.Models.BoolFlags.BoolFlag _playerBoolFlag;

        // PORTED_RVA: 0x4bd6f34
        public TutorialNotifObserver(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController controller, global::Assets.Core.Game.Battle.Character.CharacterController characterController, string boolFlagId, global::System.Collections.Generic.IDictionary<string, object> param)
        {
            _manager = manager;
            _controller = controller;
            _characterController = characterController;
            _player = _manager.Player;
            _boolFlagId = boolFlagId;
            _speechItems = param.GetStringList("speech_items");
            _duration = param.GetFloat("duration", 2f);
            _playerBoolFlag = _player.BoolFlags[_boolFlagId];
        }

        // PORTED_RVA: 0x4bd82cc
        public void Init()
        {
            _playerBoolFlag.Changed += OnChanged;
        }

        // PORTED_RVA: 0x4bd8344
        protected virtual void OnChanged()
        {
            _controller.BattleUiController.Speech(
                _characterController.CachedTransform,
                global::Assets.Core.Any.NotifyHud.NotifyHudType.Neutral,
                global::Assets.Core.Any.NotifyHud.NotifyHudPriority.Great,
                _speechItems[0],
                _duration);
        }

        // PORTED_RVA: 0x4bd83e8
        public void Dispose()
        {
            _playerBoolFlag.Changed -= OnChanged;
            OnDisposed();
        }

        // PORTED_RVA: 0x4bd8470
        protected virtual void OnDisposed()
        {
        }
    }
}
