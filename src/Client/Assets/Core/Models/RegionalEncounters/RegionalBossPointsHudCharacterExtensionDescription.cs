// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalBossPointsHudCharacterExtensionDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Avatar.View;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalBossPointsHudCharacterExtensionDescription : ExtensionControllerDescription
    {
        // PORTED_RVA: 0x5e1b260
        public RegionalBossPointsHudCharacterExtensionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
