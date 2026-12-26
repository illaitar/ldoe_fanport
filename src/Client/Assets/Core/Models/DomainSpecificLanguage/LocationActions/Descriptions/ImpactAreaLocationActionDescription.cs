// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ImpactAreaLocationActionDescription
using Client.Models.Filters.Characters;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ImpactAreaLocationActionDescription : TickLocationActionDescription
    {
        public List<string> Impacts
        {
            // PORTED_RVA: 0x45dd190
            get;
        }

        public ICharacterFilter CharacterFilter
        {
            // PORTED_RVA: 0x45dd198
            get;
        }

        public bool IncludeOwner
        {
            // PORTED_RVA: 0x45dd1a0
            get;
        }

        public float SqrDistance
        {
            // PORTED_RVA: 0x45dd1a8
            get;
        }

        public float Distance
        {
            // PORTED_RVA: 0x45dd1b0
            get;
        }

        public float Time
        {
            // PORTED_RVA: 0x45dd1b8
            get;
        }

        public bool StopOnlyOnOwnerDeath
        {
            // PORTED_RVA: 0x45dd1c0
            get;
        }

        public bool IgnoreOwnerDeath
        {
            // PORTED_RVA: 0x45dd1c8
            get;
        }

        public bool DistanceFalloff
        {
            // PORTED_RVA: 0x45dd1d0
            get;
        }

        // PORTED_RVA: 0x45dd1d8
        public ImpactAreaLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Impacts = descrNode.GetStringList("impacts");
            CharacterFilter = BuildTypedDescription<ICharacterFilter>(descrNode.TryGetNode("character_filter"));
            IncludeOwner = descrNode.GetBool("include_owner");
            float distance = descrNode.GetFloat("distance");
            SqrDistance = distance * distance;
            Distance = distance;
            Time = descrNode.GetFloat("time");
            StopOnlyOnOwnerDeath = descrNode.GetBool("stop_only_on_owner_death");
            IgnoreOwnerDeath = descrNode.GetBool("ignore_owner_death");
            if (IgnoreOwnerDeath && StopOnlyOnOwnerDeath)
            {
                IgnoreOwnerDeath = false;
            }
            DistanceFalloff = descrNode.GetBool("distance_falloff");
        }
    }
}
