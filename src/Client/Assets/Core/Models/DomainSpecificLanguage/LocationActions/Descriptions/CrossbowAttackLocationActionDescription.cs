// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CrossbowAttackLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CrossbowAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public float ArrowSpeed
        {
            // PORTED_RVA: 0x45daab4
            get;
        }

        public float ArrowShow
        {
            // PORTED_RVA: 0x45daabc
            get;
        }

        public float ArrowCharged
        {
            // PORTED_RVA: 0x45daac4
            get;
        }

        public string ChargeArrowPrefab
        {
            // PORTED_RVA: 0x45daacc
            get;
        }

        public string ArrowHitAction
        {
            // PORTED_RVA: 0x45daad4
            get;
        }

        public string ArrowMissAction
        {
            // PORTED_RVA: 0x45daadc
            get;
        }

        // PORTED_RVA: 0x45daae4
        public CrossbowAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ArrowSpeed = descrNode.GetFloat("arrow_speed");
            ArrowShow = descrNode.GetFloat("arrow_show");
            ArrowCharged = descrNode.GetFloat("arrow_charged");
            ChargeArrowPrefab = descrNode.GetString("charge_arrow_prefab", string.Empty);
            ArrowHitAction = descrNode.GetString("arrow_hit_action", string.Empty);
            ArrowMissAction = descrNode.GetString("arrow_miss_action", string.Empty);
        }
    }
}
