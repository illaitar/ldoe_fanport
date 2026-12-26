// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.WheelOfFortune.VipWheelOfFortuneWheelContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.WheelOfFortune
{
    public class VipWheelOfFortuneWheelContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.Tween.RotateAroundAxisAnimation RotateAnimation;
        public global::Assets.Core.Any.Tween.RendererFloatParamAnimation RendererAnimation;
        [global::UnityEngine.SpaceAttribute]
        public string WheelRollSound;
        public string StopWheelRollSound;
        [global::UnityEngine.SpaceAttribute]
        public int SectorsCount;
        public int AdditionalRounds;
        public float MinOffsetFromSectorBorder;
        [global::UnityEngine.SpaceAttribute]
        public float MinTime;
        public float MaxTime;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::TMPro.TextMeshProUGUI> RewardAmounts;

        // PORTED_RVA: 0x4af4d84
        public VipWheelOfFortuneWheelContainer()
        {
        }
    }
}
