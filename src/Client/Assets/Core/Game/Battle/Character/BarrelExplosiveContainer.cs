// PORTED_CLASS: Assets.Core.Game.Battle.Character.BarrelExplosiveContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class BarrelExplosiveContainer : global::Assets.Core.Game.Battle.Character.CharacterContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.SfxInstanceController BurnSfx;
        public global::Assets.Core.Any.SfxInstanceController DestructionSfx;
        public global::UnityEngine.Bounds Bounds;
        public global::Assets.Core.Game.UI.State.StateUnityEvent State;

        // PORTED_RVA: 0x4b92790
        public void SetState(int state)
        {
            if (State != null)
            {
                State.State = state;
            }
        }

        // PORTED_RVA: 0x4b9282c
        public BarrelExplosiveContainer()
        {
        }
    }
}
