// PORTED_CLASS: Assets.Core.Manager.LootDialogAnalyticsDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Manager
{
    public class LootDialogAnalyticsDescription
    {
        private readonly HashSet<string> _chests;
        private readonly HashSet<string> _locations;

        // PORTED_RVA: 0x57b5648
        public LootDialogAnalyticsDescription(IDictionary<string, object> descrNode)
        {
            _chests = descrNode.GetHashSetString("chests");
            _locations = descrNode.GetHashSetString("locations");
        }

        // PORTED_RVA: 0x57b56f0
        public bool HasChest(string chest)
        {
            return _chests.Contains(chest);
        }

        // PORTED_RVA: 0x57b5748
        public bool HasLocation(string location)
        {
            return _locations.Contains(location);
        }
    }
}
