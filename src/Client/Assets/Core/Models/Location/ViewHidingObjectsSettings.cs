// PORTED_CLASS: Assets.Core.Models.Location.ViewHidingObjectsSettings
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class ViewHidingObjectsSettings
    {
        // PORTED_RVA: 0x5d13b9c
        public int BushesShakingEnemyCountMax { get; }
        // PORTED_RVA: 0x5d13ba4
        public float BushesShakingRadius { get; }

        // PORTED_RVA: 0x5d10360
        public ViewHidingObjectsSettings(IDictionary<string, object> descrNode)
        {
            BushesShakingEnemyCountMax = descrNode.GetInt("bushes_shaking_enemy_count_max", 10);
            BushesShakingRadius = descrNode.GetFloat("bushes_shaking_radius", 7f);
        }
    }
}
