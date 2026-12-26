// PORTED_CLASS: Assets.Core.Models.Location.Spawners.SpawnerContext
using System.Collections.Generic;
using Assets.Core.Models.Builder.Rooms;
using Assets.Core.Models.Pools;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.Spawners
{
    public sealed class SpawnerContext
    {
        private const string _orderKey = "spawners";
        private const int _orderSalt = 2850625;

        // PORTED_RVA: 0x5d17f50
        public LocationModel Location { get; }
        // PORTED_RVA: 0x5d17f58
        public PoolQuota Quota { get; }

        // PORTED_RVA: 0x5d14940
        public IReadOnlyList<IRoom> Rooms => Location.RoomBreachTracker.Rooms;

        // PORTED_RVA: 0x5d177ac
        public static int OrderSeed(int locationSeed)
        {
            return SeedHash.Of(_orderKey, locationSeed ^ _orderSalt);
        }

        // PORTED_RVA: 0x5d17a04
        public SpawnerContext(LocationModel location)
        {
            Location = location;
            if (location.Description.SpawnerLimits.Count != 0)
            {
                Quota = new PoolQuota();
                Quota.Reset();
                for (int i = 0; i < location.Description.SpawnerLimits.Count; i++)
                {
                    PoolLimitDescription limit = location.Description.SpawnerLimits[i];
                    Quota.Add(limit.Id, limit.Count);
                }
            }
        }
    }
}
