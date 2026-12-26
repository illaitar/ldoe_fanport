// PORTED_CLASS: Assets.Core.Game.Battle.Character.Npc.NpcNotifyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.NotifyMarkers;
using Assets.Core.Manager;
using Assets.Core.Models.State;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character.Npc
{
    public class NpcNotifyController
    {
        private IState _state;
        private BattleController _battle;
        private CharacterController _character;
        private GameManager _manager;
        private NotifyMarkerController _notify;

        // PORTED_RVA: 0x4bcd41c
        public void Init(GameManager manager, BattleController battle, CharacterController character)
        {
            _manager = manager;
            _battle = battle;
            _character = character;
            if (!_character.Model.States.ContainsKey("npc_notify"))
            {
                return;
            }
            _state = _character.Model.States["npc_notify"];
            _state.Changed += StateOnChanged;
            ShowNotify(_state.Activated);
        }

        // PORTED_RVA: 0x4bcd8c8
        private void StateOnChanged(IState state)
        {
            ShowNotify(state.Activated);
        }

        // PORTED_RVA: 0x4bcd704
        private void ShowNotify(bool state)
        {
            if (state)
            {
                BattleUiController battleUiController = _battle.BattleUiController;
                _notify = _manager.CacheManager.Take<NotifyMarkerController>(CacheType.Object, "radio_notify");
                _notify.Init(_manager, battleUiController.MainCanvas, battleUiController.Container.MainCamera);
                _notify.Show(_character.CharacterContainer.NameTransform, 1f, Vector3.up * 30f);
                return;
            }
            if (_notify != null)
            {
                _notify.Dispose();
            }
            _notify = null;
        }

        // PORTED_RVA: 0x4bcd97c
        public void Dispose()
        {
            ShowNotify(false);
            if (_state != null)
            {
                _state.Changed -= StateOnChanged;
            }
        }

        // PORTED_RVA: 0x4bcda88
        public NpcNotifyController()
        {
        }
    }
}
