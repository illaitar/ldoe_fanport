// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Minimap.EmptyMiniMapPointerStrategy
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Minimap
{
    public sealed class EmptyMiniMapPointerStrategy : IMiniMapPointerStrategy
    {
        public static readonly EmptyMiniMapPointerStrategy Instance = new EmptyMiniMapPointerStrategy();

        // PORTED_RVA: 0x4cd6f98
        public bool ArePointersEnabled => false;

        // PORTED_RVA: 0x4cd6fa0
        public bool IsExploredOnApproach => false;

        // PORTED_RVA: 0x4cd6fa8
        public bool IsIconRequired => true;

        // PORTED_RVA: 0x4cd6fb0
        public MiniMapPointerViewState GetViewState(bool isExplored, bool isPointerCenterVisible)
        {
            return MiniMapPointerViewState.Hidden;
        }

        // PORTED_RVA: 0x4cd6fb8
        private EmptyMiniMapPointerStrategy()
        {
        }
    }
}
