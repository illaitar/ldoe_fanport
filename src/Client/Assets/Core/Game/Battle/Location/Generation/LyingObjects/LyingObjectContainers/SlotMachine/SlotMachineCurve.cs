// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.SlotMachineCurve
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine
{
    [global::System.Serializable]
    public class SlotMachineCurve
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.AnimationCurve Curve;
        public global::UnityEngine.AnimationCurve BlurCurve;
        [global::UnityEngine.SpaceAttribute]
        public float AdditionalTime;
        [global::UnityEngine.SpaceAttribute]
        public int NoneWeight;
        public int SimpleWeight;
        public int GoodWeight;
        public int SuperWeight;

        // PORTED_RVA: 0x4af6aa0
        public SlotMachineCurve()
        {
        }
    }
}
