// PORTED_CLASS: Assets.Core.Models.Builder.Building.TurretBuildingDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class TurretBuildingDescription : CollectionFurnitureBuildingDescription
    {
        private readonly string _avatarId;
        private readonly float _attackRadius;
        private readonly float _attackConeAngle;
        private readonly string _brokenRequirementId;

        // PORTED_RVA: 0x5ef5f24
        public IReward RespawnReward { get; }

        // PORTED_RVA: 0x5ef60cc
        public string AvatarId => _avatarId;

        // PORTED_RVA: 0x5ef60d4
        public float AttackRadius => _attackRadius;

        // PORTED_RVA: 0x5ef60dc
        public float AttackConeAngle => _attackConeAngle;

        // PORTED_RVA: 0x5ef60e4
        public string BrokenRequirement => _brokenRequirementId;

        // PORTED_RVA: 0x5ef5f2c
        public TurretBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _avatarId = descrNode.GetString("avatar", string.Empty);
            _attackRadius = descrNode.GetFloat("attack_radius", 0f);
            _attackConeAngle = descrNode.GetFloat("attack_cone_angle", 0f);
            _brokenRequirementId = descrNode.GetString("broken_requirement", "false_requirement");
            RespawnReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("respawn_reward"));
        }
    }
}
