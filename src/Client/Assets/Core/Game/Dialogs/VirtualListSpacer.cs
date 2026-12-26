// PORTED_CLASS: Assets.Core.Game.Dialogs.VirtualListSpacer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class VirtualListSpacer : VisualElement
    {
        // PORTED_RVA: 0x4d52740
        public VirtualListSpacer()
        {
            pickingMode = PickingMode.Ignore;
            style.flexShrink = 0f;
            style.width = 0f;
            style.height = 0f;
        }
    }
}
