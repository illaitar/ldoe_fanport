// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.TankHeartContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class TankHeartContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Transform HearTransform;
        public global::UnityEngine.Transform StickTransform;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.SfxInstanceController BleedingFx;

        // PORTED_RVA: 0x4aaceb4
        public TankHeartContainer()
        {
        }
    }
}
