// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Minimap.RaidMiniMapPointerStrategy
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Minimap
{
    public sealed class RaidMiniMapPointerStrategy : IMiniMapPointerStrategy
    {
        // PORTED_RVA: 0x4cd7064
        public bool ArePointersEnabled => true;

        // PORTED_RVA: 0x4cd706c
        public bool IsExploredOnApproach => false;

        // PORTED_RVA: 0x4cd7074
        public bool IsIconRequired => false;

        // PORTED_RVA: 0x4cd707c
        public MiniMapPointerViewState GetViewState(bool isExplored, bool isPointerCenterVisible)
        {
            if (!isPointerCenterVisible && isExplored)
            {
                return MiniMapPointerViewState.UnknownPointer;
            }

            return MiniMapPointerViewState.Hidden;
        }

        // PORTED_RVA: 0x4cd7090
        public RaidMiniMapPointerStrategy()
        {
        }
    }
}
