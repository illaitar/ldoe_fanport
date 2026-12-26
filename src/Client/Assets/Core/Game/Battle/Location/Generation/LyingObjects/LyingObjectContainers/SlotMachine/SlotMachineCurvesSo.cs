// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.SlotMachineCurvesSo
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine
{
    public class SlotMachineCurvesSo : global::UnityEngine.ScriptableObject
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        public float BaseMinTime;
        public float BaseMaxTime;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.SlotMachineCurve[] Curves;

        // PORTED_RVA: 0x4af6aa8
        public SlotMachineCurvesSo()
        {
            BaseMinTime = 1.2f;
            BaseMaxTime = 1.7f;
        }
    }
}
