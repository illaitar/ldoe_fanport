// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.LootObjectRaidTarget
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget
{
    public class LootObjectRaidTarget : global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.RaidTarget
    {
        private readonly global::Assets.Core.Models.LootObjects.LootObjectModel _lootObject;

        public override global::Assets.Core.Models.InventoryModels.IInventories Inventories
        {
            // PORTED_RVA: 0x5ed61e8
            get => _lootObject.Inventories;
        }

        // PORTED_RVA: 0x5ecc9a4
        public LootObjectRaidTarget(global::Client.Models.References.References references, global::Assets.Core.Models.LootObjects.LootObjectModel lootObject)
            : base(references)
        {
            _lootObject = lootObject;
        }

        // PORTED_RVA: 0x5ed6164
        public override float GetRadius()
        {
            return _lootObject.InitedRadius;
        }

        // PORTED_RVA: 0x5ed617c
        public override global::UnityEngine.Vector3 GetCoordinates(global::Assets.Core.Models.Users.LocationModel location)
        {
            return _lootObject.InitedUsePosition;
        }

        // PORTED_RVA: 0x5ed6198
        public override void SetRaided(global::Assets.Core.Models.Users.Player player, global::Assets.Core.Models.Users.LocationModel location)
        {
            _lootObject.UnlockModel.Unlock(location, player.Context.Arguments);
        }
    }
}
