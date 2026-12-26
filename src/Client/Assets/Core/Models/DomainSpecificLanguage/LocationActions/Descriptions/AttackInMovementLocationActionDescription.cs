// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.AttackInMovementLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class AttackInMovementLocationActionDescription : RectangleWeaponAttackLocationActionDescription
    {
        public float Speed
        {
            // PORTED_RVA: 0x45d6630
            get;
        }

        public float Acceleration
        {
            // PORTED_RVA: 0x45d6638
            get;
        }

        public IReward ChargeInterruptedReward
        {
            // PORTED_RVA: 0x45d6640
            get;
        }

        public bool IsBoundsObstacle
        {
            // PORTED_RVA: 0x45d6648
            get;
        }

        // PORTED_RVA: 0x45d6650
        public AttackInMovementLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Acceleration = descrNode.GetFloat("acceleration");
            Speed = descrNode.GetFloat("speed");
            ChargeInterruptedReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("charge_interrupted_reward"));
            IsBoundsObstacle = descrNode.GetBool("is_bounds_obstacle", true);
        }
    }
}
