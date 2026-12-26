// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.AtvHarpoonShotLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class AtvHarpoonShotLocationActionDescription : LocationActionDescriptionBase
    {
        public string PrefabName
        {
            // PORTED_RVA: 0x45d6e14
            get;
        }

        public string StackId
        {
            // PORTED_RVA: 0x45d6e1c
            get;
        }

        public int ShotCost
        {
            // PORTED_RVA: 0x45d6e24
            get;
        }

        public float PullDistance
        {
            // PORTED_RVA: 0x45d6e2c
            get;
        }

        public float PullTime
        {
            // PORTED_RVA: 0x45d6e34
            get;
        }

        public float BreakAngle
        {
            // PORTED_RVA: 0x45d6e3c
            get;
        }

        // PORTED_RVA: 0x45d6e44
        public AtvHarpoonShotLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PrefabName = descrNode.GetString("prefab_name", string.Empty);
            StackId = descrNode.GetString("stack_id", string.Empty);
            ShotCost = descrNode.GetInt("shot_cost");
            PullDistance = descrNode.GetFloat("pull_distance");
            PullTime = descrNode.GetFloat("pull_time");
            BreakAngle = descrNode.GetFloat("break_angle");
        }
    }
}
