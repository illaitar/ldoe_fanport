// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.CorpseLootRaidTarget
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget
{
    public class CorpseLootRaidTarget : global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.RaidTarget
    {
        private readonly global::Assets.Core.Models.Characters.CharacterModel _character;

        public override global::Assets.Core.Models.InventoryModels.IInventories Inventories
        {
            // PORTED_RVA: 0x5ed611c
            get => _character.Inventories;
        }

        // PORTED_RVA: 0x5ed60d8
        public CorpseLootRaidTarget(global::Client.Models.References.References references, global::Assets.Core.Models.Characters.CharacterModel character)
            : base(references)
        {
            _character = character;
        }

        // PORTED_RVA: 0x5ed6134
        public override float GetRadius()
        {
            return 0.8f;
        }

        // PORTED_RVA: 0x5ed6140
        public override global::UnityEngine.Vector3 GetCoordinates(global::Assets.Core.Models.Users.LocationModel location)
        {
            return _character.Position;
        }

        // PORTED_RVA: 0x5ed6160
        public override void SetRaided(global::Assets.Core.Models.Users.Player player, global::Assets.Core.Models.Users.LocationModel location)
        {
        }
    }
}
