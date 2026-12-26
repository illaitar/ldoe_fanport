// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.RaidTarget
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget
{
    public abstract class RaidTarget : global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.IRaidTarget
    {
        protected readonly global::Client.Models.References.References _references;

        public abstract global::Assets.Core.Models.InventoryModels.IInventories Inventories { get; }

        // PORTED_RVA: 0x5ed5acc
        protected RaidTarget(global::Client.Models.References.References references)
        {
            _references = references;
        }

        public abstract float GetRadius();
        public abstract global::UnityEngine.Vector3 GetCoordinates(global::Assets.Core.Models.Users.LocationModel location);
        public abstract void SetRaided(global::Assets.Core.Models.Users.Player player, global::Assets.Core.Models.Users.LocationModel location);
    }
}
