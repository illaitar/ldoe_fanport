// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.SlotMachineAnimationState
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine
{
    [global::System.Serializable]
    public class SlotMachineAnimationState
    {
        [global::UnityEngine.SpaceAttribute]
        public int IncStepMin;
        public int IncStepMax;
        [global::UnityEngine.SpaceAttribute]
        public int Experience;
        [global::UnityEngine.SpaceAttribute]
        public string SoundId;
        public global::Assets.Core.Any.Tween.TweenAnimation Animation;

        // PORTED_RVA: 0x4af6a90
        public SlotMachineAnimationState()
        {
            IncStepMin = 1;
            IncStepMax = 1;
        }
    }
}
