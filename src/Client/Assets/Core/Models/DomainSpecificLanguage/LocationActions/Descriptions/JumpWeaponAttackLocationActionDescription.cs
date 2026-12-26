// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.JumpWeaponAttackLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class JumpWeaponAttackLocationActionDescription : RadiusWeaponAttackLocationActionDescription
    {
        public IAmount CoeffJumpDistanceToHeight
        {
            // PORTED_RVA: 0x45ddad4
            get;
        }

        public IAmount SpeedCoeff
        {
            // PORTED_RVA: 0x45ddadc
            get;
        }

        public IPointOfInterest TargetPoint
        {
            // PORTED_RVA: 0x45ddae4
            get;
        }

        public IAmount PrepareTime
        {
            // PORTED_RVA: 0x45ddaec
            get;
        }

        public IAmount MinAttackDistance
        {
            // PORTED_RVA: 0x45ddaf4
            get;
        }

        public IAmount MaxAttackDistance
        {
            // PORTED_RVA: 0x45ddafc
            get;
        }

        public IReward CanceledByDistanceReward
        {
            // PORTED_RVA: 0x45ddb04
            get;
        }

        public IReward CanceledByObstacleReward
        {
            // PORTED_RVA: 0x45ddb0c
            get;
        }

        public string[] ObstacleLayers
        {
            // PORTED_RVA: 0x45ddb14
            get;
        }

        public IRequirement NeedAttack
        {
            // PORTED_RVA: 0x45ddb1c
            get;
        }

        public bool ConstraintStartPositionY
        {
            // PORTED_RVA: 0x45ddb24
            get;
        }

        public bool ConstraintEndPositionY
        {
            // PORTED_RVA: 0x45ddb2c
            get;
        }

        // PORTED_RVA: 0x45ddb34
        public JumpWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CoeffJumpDistanceToHeight = BuildTypedDescription<IAmount>(descrNode.GetValue("coeff_jump_distance_to_height", 0.25));
            SpeedCoeff = BuildTypedDescription<IAmount>(descrNode.GetValue("speed_coeff", 1));
            TargetPoint = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("target_point"));
            PrepareTime = BuildTypedDescription<IAmount>(descrNode.GetValue<object>("prepare_time"));
            MinAttackDistance = BuildTypedDescription<IAmount>(descrNode.GetValue<object>("min_attack_distance"));
            MaxAttackDistance = BuildTypedDescription<IAmount>(descrNode.GetValue<object>("max_attack_distance"));
            CanceledByDistanceReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("canceled_by_distance_reward"));
            CanceledByObstacleReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("canceled_by_obstacle_reward"));
            ObstacleLayers = descrNode.GetStringList("obstacle_layers").ToArray();
            NeedAttack = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("need_attack"));
            ConstraintStartPositionY = descrNode.GetBool("constraint_start_position_y", true);
            ConstraintEndPositionY = descrNode.GetBool("constraint_end_position_y", true);
        }
    }
}
