// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PatrolTreeNodeDescription
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class PatrolTreeNodeDescription : BehaviourTreeNodeDescription<PatrolTreeNode>, IMultiplePointsMovementTreeNodeDescription
    {
        // PORTED_RVA: 0x4699478
        public IMovementPointsSource Points { get; }

        // PORTED_RVA: 0x4699480
        public bool WaitBetweenPoints { get; }

        // PORTED_RVA: 0x4699488
        public bool MoveOnCycle { get; }

        // PORTED_RVA: 0x4699490
        public float SpeedModifier { get; }

        // PORTED_RVA: 0x4699498
        public float Indent { get; }

        // PORTED_RVA: 0x46994a0
        public bool AdjustSpeed { get; }

        // PORTED_RVA: 0x46994a8
        public bool StrictMoveConfirm { get; }

        // PORTED_RVA: 0x46994b0
        public bool StartWayFromClosestPoint { get; }

        // PORTED_RVA: 0x46994b8
        public ValueTuple<float, float> PauseBetweenPoints { get; }

        // PORTED_RVA: 0x46994c0
        public PatrolTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Points = MovementPointsSources.Build(descrNode);
            WaitBetweenPoints = descrNode.GetBool("wait_between_points", true);
            MoveOnCycle = descrNode.GetBool("move_on_cycle", false);
            SpeedModifier = descrNode.GetFloat("speed_modifier", 1f);
            Indent = descrNode.GetFloat("indent", 0.5f);
            AdjustSpeed = descrNode.GetBool("adjust_speed", true);
            StrictMoveConfirm = descrNode.GetBool("strict_move_confirm", true);
            StartWayFromClosestPoint = descrNode.GetBool("start_way_from_closest_point", true);
            List<float> pauses = descrNode.GetFloatList("pause_between_points");
            if (pauses.Count > 1)
            {
                PauseBetweenPoints = new ValueTuple<float, float>(pauses[0], pauses[1]);
            }
        }
    }
}
