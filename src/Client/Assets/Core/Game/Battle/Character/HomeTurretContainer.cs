// PORTED_CLASS: Assets.Core.Game.Battle.Character.HomeTurretContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class HomeTurretContainer : global::Assets.Core.Game.Battle.Character.CharacterContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject MiniMapIconEnemyBase;
        public global::Assets.Core.Any.FreezeTransform FreezeTransform;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.SfxInstanceController DestructionSfx;

        // PORTED_RVA: 0x4bbede0
        public void SetActiveRenderrers(bool state)
        {
            foreach (global::UnityEngine.Renderer renderer in Renderers)
            {
                renderer.enabled = state;
            }
        }

        // PORTED_RVA: 0x4bbef20
        public void SetSelected(bool value)
        {
            FreezeTransform.FreezeRotation = !value;
        }

        // PORTED_RVA: 0x4bbef40
        public HomeTurretContainer()
        {
        }
    }
}
