// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Minimap.ExplorationMiniMapPointerStrategy
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Minimap
{
    public sealed class ExplorationMiniMapPointerStrategy : IMiniMapPointerStrategy
    {
        // PORTED_RVA: 0x4cd7028
        public bool ArePointersEnabled => true;

        // PORTED_RVA: 0x4cd7030
        public bool IsExploredOnApproach => true;

        // PORTED_RVA: 0x4cd7038
        public bool IsIconRequired => true;

        // PORTED_RVA: 0x4cd7040
        public MiniMapPointerViewState GetViewState(bool isExplored, bool isPointerCenterVisible)
        {
            if (!isExplored)
            {
                return MiniMapPointerViewState.UnknownPointer;
            }

            return isPointerCenterVisible ? MiniMapPointerViewState.Area : MiniMapPointerViewState.Pointer;
        }

        // PORTED_RVA: 0x4cd705c
        public ExplorationMiniMapPointerStrategy()
        {
        }
    }
}
