// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterStatusController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterStatusController
    {
        private readonly global::Assets.Core.Game.Battle.Character.CharacterStatus.DefecateStatusChecker _defecateStatus;
        private readonly global::Assets.Core.Game.Battle.Character.CharacterStatus.CleanlinessStatusChecker _cleanlinessStatus;
        private readonly global::Assets.Core.Game.Battle.Character.CharacterStatus.StunStatusChecker _stunStatus;

        // PORTED_RVA: 0x4bbe284
        public CharacterStatusController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Character.CharacterController character)
        {
            _defecateStatus = new global::Assets.Core.Game.Battle.Character.CharacterStatus.DefecateStatusChecker(
                manager,
                character,
                character.Model.Stats.Get<global::Assets.Core.Models.Resources.ConsumableResource>("defecate"));
            _cleanlinessStatus = new global::Assets.Core.Game.Battle.Character.CharacterStatus.CleanlinessStatusChecker(
                manager,
                character,
                character.Model.Stats.Get<global::Assets.Core.Models.Resources.ConsumableResource>("cleanliness"));
            _stunStatus = new global::Assets.Core.Game.Battle.Character.CharacterStatus.StunStatusChecker(manager, character);
        }

        // PORTED_RVA: 0x4bbe504
        public void Init()
        {
            _defecateStatus.Init();
            _cleanlinessStatus.Init();
            _stunStatus.Init();
        }

        // PORTED_RVA: 0x4bbe54c
        public void Dispose()
        {
            _defecateStatus.Dispose();
            _cleanlinessStatus.Dispose();
            _stunStatus.Dispose();
        }
    }
}
