// PORTED_CLASS: Assets.Core.Models.Companions.CompanionCommand
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.Companions
{
    public readonly struct CompanionCommand
    {
        public readonly string Id;
        public readonly bool HasPosition;
        public readonly Vector3 Position;
        public readonly string TargetUid;

        // PORTED_RVA: 0x6091914
        private CompanionCommand(string id, bool hasPosition, Vector3 position, string targetUid)
        {
            Id = id;
            HasPosition = hasPosition;
            Position = position;
            TargetUid = targetUid ?? string.Empty;
        }

        // PORTED_RVA: 0x6091988
        public static CompanionCommand Auto(string id)
        {
            return new CompanionCommand(id, false, Vector3.zero, string.Empty);
        }

        // PORTED_RVA: 0x6091a24
        public static CompanionCommand AtPoint(string id, Vector3 position)
        {
            return new CompanionCommand(id, true, position, string.Empty);
        }

        // PORTED_RVA: 0x6091a94
        public static CompanionCommand OnTarget(string id, string targetUid, Vector3 targetPosition)
        {
            return new CompanionCommand(id, true, targetPosition, targetUid);
        }

        // PORTED_RVA: 0x6091ab0
        public static bool TryOnObject(string id, LocationModel location, LocationObjectModel target, out CompanionCommand command)
        {
            command = default;
            if (!location.LocationObjects.TryGetIndex(target, out string uid))
            {
                if (!(target is LootObjectModel loot) || !location.LootObjects.TryGetIndex(loot, out uid))
                {
                    return false;
                }
            }
            command = new CompanionCommand(id, true, target.Position, uid);
            return true;
        }
    }
}
