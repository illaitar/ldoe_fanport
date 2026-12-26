// PORTED_CLASS: Assets.Core.Manager.ModelViews.BuilderModeModelView
using System;
using Assets.Core.Game.Battle.Gui.UIHighlightTips;
using Assets.Core.Manager.StructureStorage;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using LdoeClient.Utils;

namespace Assets.Core.Manager.ModelViews
{
    public class BuilderModeModelView
    {
        // PORTED_RVA: 0x5836c48
        public event Action OnCloseBuilderMode;

        // PORTED_RVA: 0x5836d80
        public event Action OnOpenBuilderMode;

        // PORTED_RVA: 0x5836eb8
        public event Action<string> OnUpgradeBuilding;

        // PORTED_RVA: 0x5837018
        public event Action<StructureHighlightTipModel> StructureHighlighted;

        // PORTED_RVA: 0x5837178
        public bool IsBuilderMode { get; private set; }

        // PORTED_RVA: 0x5837188
        public ValueTuple<StructureHighlightTipModel, StructureElementObject> HighlightedStructureElementObject { get; private set; }

        // PORTED_RVA: 0x58371a0
        public Selection<IBuilding> SelectedBuilding { get; } = new Selection<IBuilding>();

        // PORTED_RVA: 0x58371a8
        public StructureView DraftedStructure { get; set; }

        // PORTED_RVA: 0x58371b8
        public void SetBuilderMode(bool state)
        {
            IsBuilderMode = state;
            if (state)
            {
                CallOpenBuilderMode();
            }
            else
            {
                CallCloseBuilderMode();
            }
        }

        // PORTED_RVA: 0x583721c
        public bool HighlightTip(StructureElementObject structure, StructureHighlightTipDescription description)
        {
            ClearCurrentTip();
            var model = new StructureHighlightTipModel(description);
            HighlightedStructureElementObject = new ValueTuple<StructureHighlightTipModel, StructureElementObject>(model, structure);
            CallShowCurrentHighlight();
            return true;
        }

        // PORTED_RVA: 0x58373a0
        public void HideCurrentHighlight()
        {
            ClearCurrentTip();
        }

        // PORTED_RVA: 0x5837380
        private void CallShowCurrentHighlight()
        {
            StructureHighlighted?.Invoke(HighlightedStructureElementObject.Item1);
        }

        // PORTED_RVA: 0x58372fc
        private void ClearCurrentTip()
        {
            HighlightedStructureElementObject.Item1?.Complete();
            HighlightedStructureElementObject = new ValueTuple<StructureHighlightTipModel, StructureElementObject>(null, null);
        }

        // PORTED_RVA: 0x58371e4
        private void CallOpenBuilderMode()
        {
            OnOpenBuilderMode?.Invoke();
        }

        // PORTED_RVA: 0x5837200
        public void CallCloseBuilderMode()
        {
            OnCloseBuilderMode?.Invoke();
        }

        // PORTED_RVA: 0x58373a4
        public void CallBuildingUpgrade(string buildingId)
        {
            OnUpgradeBuilding?.Invoke(buildingId);
        }

        // PORTED_RVA: 0x58373c0
        public void ClearSubscriptions()
        {
            OnOpenBuilderMode = null;
            OnCloseBuilderMode = null;
        }

        // PORTED_RVA: 0x58373e8
        public BuilderModeModelView()
        {
        }
    }
}
