// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadCellPartTemplates
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class TrophyRoadCellPartTemplates
    {
        private readonly VisualElement _cloneHost;

        public VisualTreeAsset Glow { get; }
        public VisualTreeAsset Blueprint { get; }
        public VisualTreeAsset BlueprintStack { get; }
        public VisualTreeAsset Rank { get; }
        public VisualTreeAsset CatRank { get; }
        public VisualTreeAsset ArmorIcon { get; }
        public VisualTreeAsset Modifications { get; }
        public VisualTreeAsset Lock { get; }
        public VisualTreeAsset ClaimedMark { get; }

        // PORTED_RVA: 0x4d70ef8
        public TrophyRoadCellPartTemplates(UiToolkitWindowContainer window)
        {
            _cloneHost = new VisualElement();
            Glow = window.FindTemplate("TrophyRoadCellGlow");
            Blueprint = window.FindTemplate("TrophyRoadCellBlueprint");
            BlueprintStack = window.FindTemplate("TrophyRoadCellBlueprintStack");
            Rank = window.FindTemplate("TrophyRoadCellRank");
            CatRank = window.FindTemplate("TrophyRoadCellCatRank");
            ArmorIcon = window.FindTemplate("TrophyRoadCellArmorIcon");
            Modifications = window.FindTemplate("TrophyRoadCellModifications");
            Lock = window.FindTemplate("TrophyRoadCellLock");
            ClaimedMark = window.FindTemplate("TrophyRoadCellClaimedMark");
        }

        // PORTED_RVA: 0x4d706d4
        public VisualElement Clone(VisualTreeAsset template)
        {
            int childCount = _cloneHost.childCount;
            template.CloneTree(_cloneHost);
            VisualElement element = _cloneHost[childCount];
            element.RemoveFromHierarchy();
            return element;
        }
    }
}
