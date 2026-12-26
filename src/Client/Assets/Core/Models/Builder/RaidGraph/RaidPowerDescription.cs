// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.RaidPowerDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Models.Builder.RaidGraph
{
    public class RaidPowerDescription : global::Assets.Core.Models.Description.Description
    {
        private float _attackPower;
        private float _overallPower;

        public float AttackPower
        {
            // PORTED_RVA: 0x5ed5138
            get => _attackPower;
        }

        public float OverallPower
        {
            // PORTED_RVA: 0x5ed5140
            get => _overallPower;
        }

        // PORTED_RVA: 0x5ed5078
        public RaidPowerDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _attackPower = descrNode.GetFloat("attack_power");
            _overallPower = descrNode.GetFloat("overall_power");
        }
    }
}
