// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.TaskAnimationStruct
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.QuestsNew.View
{
    public readonly struct TaskAnimationStruct
    {
        // PORTED_RVA: 0x5c7113c
        public TaskAnimationStateEnum AnimationState { get; }

        // PORTED_RVA: 0x5c71144
        public string Id { get; }

        // PORTED_RVA: 0x5c7114c
        public int Priority { get; }

        // PORTED_RVA: 0x5c64cf0
        public TaskAnimationStruct(string id, TaskAnimationStateEnum animationState, int priority)
        {
            Id = id;
            AnimationState = animationState;
            Priority = priority;
        }
    }
}
