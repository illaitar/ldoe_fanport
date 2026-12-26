// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.FlareLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class FlareLocationActionDescription : LocationActionDescriptionBase
    {
        public float Modifier
        {
            // PORTED_RVA: 0x45dc4b4
            get;
        }

        public float FlySpeed
        {
            // PORTED_RVA: 0x45dc4bc
            get;
        }

        public float PeriodTime
        {
            // PORTED_RVA: 0x45dc4c4
            get;
        }

        public float MissDistance
        {
            // PORTED_RVA: 0x45dc4cc
            get;
        }

        public int Damage
        {
            // PORTED_RVA: 0x45dc4d4
            get;
        }

        public int Count
        {
            // PORTED_RVA: 0x45dc4dc
            get;
        }

        // PORTED_RVA: 0x45dc4e4
        public FlareLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Modifier = descrNode.GetFloat("modifier");
            FlySpeed = descrNode.GetFloat("fly_speed");
            PeriodTime = descrNode.GetFloat("period_time");
            MissDistance = descrNode.GetFloat("miss_distance");
            Damage = descrNode.GetInt("damage");
            Count = descrNode.GetInt("count");
        }
    }
}
