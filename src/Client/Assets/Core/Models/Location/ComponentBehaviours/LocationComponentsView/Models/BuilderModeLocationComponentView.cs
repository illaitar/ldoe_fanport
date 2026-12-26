// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.BuilderModeLocationComponentView
using System;
using Assets.Core.Game.Battle.Gui.BuilderUI.Tabs;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models
{
    public class BuilderModeLocationComponentView : LocationComponentViewBase<SimpleLocationComponentViewDescription>
    {
        private BuilderMode _builderMode;
        private SupplyViewState _supplyMode;

        // PORTED_RVA: 0x5d2bee8
        // PORTED_RVA: 0x5d2c110
        public event Action<SupplyViewState> SupplyModeChanged;

        public BuilderMode BuilderMode
        {
            // PORTED_RVA: 0x5d2d194
            get => _builderMode;
            // PORTED_RVA: 0x5d2d19c
            set
            {
                if (_builderMode != value)
                {
                    _builderMode = value;
                    CallChanged();
                }
            }
        }

        public SupplyViewState SupplyViewState
        {
            // PORTED_RVA: 0x5d2d204
            get => _supplyMode;
            // PORTED_RVA: 0x5d2d20c
            set
            {
                if (_supplyMode != value)
                {
                    _supplyMode = value;
                    SupplyModeChanged?.Invoke(value);
                }
            }
        }

        // PORTED_RVA: 0x5d2d238
        public BuilderModeLocationComponentView(SimpleLocationComponentViewDescription description, LocationModelView locationView)
            : base(description, locationView)
        {
            _builderMode = BuilderMode.None;
            _supplyMode = SupplyViewState.None;
        }
    }
}
