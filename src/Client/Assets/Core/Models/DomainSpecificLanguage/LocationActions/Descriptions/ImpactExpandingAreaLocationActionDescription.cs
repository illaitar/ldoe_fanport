// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ImpactExpandingAreaLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ImpactExpandingAreaLocationActionDescription : TickLocationActionDescription
    {
        public List<string> Impacts
        {
            // PORTED_RVA: 0x45dd3f4
            get;
            // PORTED_RVA: 0x45dd3fc
            private set;
        }

        public IRequirement GrowthRequirement
        {
            // PORTED_RVA: 0x45dd404
            get;
            // PORTED_RVA: 0x45dd40c
            private set;
        }

        public float MinRadius
        {
            // PORTED_RVA: 0x45dd414
            get;
            // PORTED_RVA: 0x45dd41c
            private set;
        }

        public float MaxRadius
        {
            // PORTED_RVA: 0x45dd424
            get;
            // PORTED_RVA: 0x45dd42c
            private set;
        }

        public float GrowthTime
        {
            // PORTED_RVA: 0x45dd434
            get;
            // PORTED_RVA: 0x45dd43c
            private set;
        }

        public float CollapseTime
        {
            // PORTED_RVA: 0x45dd444
            get;
            // PORTED_RVA: 0x45dd44c
            private set;
        }

        public float CollapseDelay
        {
            // PORTED_RVA: 0x45dd454
            get;
            // PORTED_RVA: 0x45dd45c
            private set;
        }

        // PORTED_RVA: 0x45dd464
        public ImpactExpandingAreaLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            GrowthRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("growth_requirement"));
            Impacts = descrNode.GetStringList("impacts");
            MinRadius = descrNode.GetFloat("min_radius");
            MaxRadius = descrNode.GetFloat("max_radius");
            GrowthTime = descrNode.GetFloat("growth_time");
            CollapseTime = descrNode.GetFloat("collapse_time");
            CollapseDelay = descrNode.GetFloat("collapse_delay");
        }
    }
}
