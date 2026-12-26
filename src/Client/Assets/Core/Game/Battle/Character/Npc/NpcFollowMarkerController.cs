// PORTED_CLASS: Assets.Core.Game.Battle.Character.Npc.NpcFollowMarkerController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.Npc
{
    public class NpcFollowMarkerController
    {
        private global::Assets.Core.Models.State.IState _state;
        private global::Assets.Core.Game.Battle.BattleController _battle;
        private global::Assets.Core.Game.Battle.Character.CharacterController _character;
        private global::Assets.Core.Any.FollowTransformTarget _followTarget;

        // PORTED_RVA: 0x4bccf30
        public void Init(global::Assets.Core.Game.Battle.BattleController battle, global::Assets.Core.Game.Battle.Character.CharacterController character)
        {
            _battle = battle;
            _character = character;
            _followTarget = new global::Assets.Core.Any.FollowTransformTarget(_character.CachedTransform, false);
            _state = _character.Model.States["nps_follow_marker"];
            _state.Changed += StateOnChanged;
            if (_state.Activated)
            {
                Follow(true);
            }
        }

        // PORTED_RVA: 0x4bcd24c
        private void StateOnChanged(global::Assets.Core.Models.State.IState state)
        {
            Follow(state.Activated);
        }

        // PORTED_RVA: 0x4bcd1e4
        private void Follow(bool activated)
        {
            if (activated)
            {
                _battle.BattleUiController.Container.HealerFollowPointer.Follow(_followTarget);
            }
            else
            {
                _battle.BattleUiController.Container.HealerFollowPointer.StopFollow();
            }
        }

        // PORTED_RVA: 0x4bcd300
        public void Dispose()
        {
            _state.Changed -= StateOnChanged;
            Follow(false);
            _followTarget.Dispose();
        }

        // PORTED_RVA: 0x4bcd414
        public NpcFollowMarkerController()
        {
        }
    }
}
