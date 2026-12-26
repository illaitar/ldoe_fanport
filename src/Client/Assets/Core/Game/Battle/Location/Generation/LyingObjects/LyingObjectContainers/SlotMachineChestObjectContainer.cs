// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachineChestObjectContainer
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class SlotMachineChestObjectContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Builder.IHidableObjectContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject VisibleObject;
        public global::UnityEngine.GameObject HideObject;

        // PORTED_RVA: 0x4af0a20
        public void SetVisible(bool visible)
        {
            VisibleObject.SetSafeActive(visible);
            HideObject.SetSafeActive(!visible);
        }

        // PORTED_RVA: 0x4af0a58
        public SlotMachineChestObjectContainer()
        {
        }
    }
}
