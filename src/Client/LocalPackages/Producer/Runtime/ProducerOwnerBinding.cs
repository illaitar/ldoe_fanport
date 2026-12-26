// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerOwnerBinding
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;

namespace LocalPackages.Producer.Runtime
{
    public static class ProducerOwnerBinding
    {
        public const string OwnerTrackingKey = "owner";

        // PORTED_RVA: 0x5f09fc0
        public static string ResolveOwnerUid(IProducerContext context)
        {
            if (context == null)
                return null;

            SpawnedEntitiesTracker tracker = context.EntityTracker;
            if (tracker == null)
                return null;

            HashSet<string> uids = tracker.GetAll(OwnerTrackingKey);
            if (uids == null)
                return null;

            foreach (string uid in uids)
                return uid;

            return null;
        }
    }
}
