// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.MinigunContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class MinigunContainer : global::Assets.Core.Game.Battle.Equipment.WeaponContainer
    {
        public global::Assets.Core.Game.Battle.Equipment.OverheatFxController OverheatFxController;
        public global::Assets.Core.Game.Battle.Equipment.RotorRotationFxController RotorRotationFxController;

        // PORTED_RVA: 0x4aab990
        public MinigunContainer()
        {
        }
    }
}
