// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RandomMoveBetweenPointsDescription
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RandomMoveBetweenPointsDescription : BehaviourTreeNodeDescription<RandomMoveBetweenPointsTreeNode>, IMultiplePointsMovementTreeNodeDescription
    {
        // PORTED_RVA: 0x469c0d8
        public IMovementPointsSource Points { get; }

        // PORTED_RVA: 0x469c0e0
        public bool WaitBetweenPoints { get; }

        // PORTED_RVA: 0x469c0e8
        public float SpeedModifier { get; }

        // PORTED_RVA: 0x469c0f0
        public float Indent { get; }

        // PORTED_RVA: 0x469c0f8
        public bool AdjustSpeed { get; }

        // PORTED_RVA: 0x469c100
        public bool StrictMoveConfirm { get; }

        // PORTED_RVA: 0x469c108
        public int DontRepeatPreviousPointsCount { get; }

        // PORTED_RVA: 0x469c110
        public ValueTuple<float, float> PauseBetweenPoints { get; }

        // PORTED_RVA: 0x469c118
        public RandomMoveBetweenPointsDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Points = MovementPointsSources.Build(descrNode);
            WaitBetweenPoints = descrNode.GetBool("wait_between_points", true);
            SpeedModifier = descrNode.GetFloat("speed_modifier", 1f);
            Indent = descrNode.GetFloat("indent", 0.5f);
            AdjustSpeed = descrNode.GetBool("adjust_speed", true);
            StrictMoveConfirm = descrNode.GetBool("strict_move_confirm", true);
            DontRepeatPreviousPointsCount = descrNode.GetInt("dont_repeat_previous_points_count", 0);
            List<float> floatList = descrNode.GetFloatList("pause_between_points");
            if (floatList.Count > 1)
            {
                PauseBetweenPoints = new ValueTuple<float, float>(floatList[0], floatList[1]);
            }
        }
    }
}
