// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.PipeSelectorLocationViewComponent
using System;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models
{
    public class PipeSelectorLocationViewComponent : LocationComponentViewBase<SimpleLocationComponentViewDescription>
    {
        private bool _enable;
        private int _cellIndex;

        // PORTED_RVA: 0x5d2836c
        // PORTED_RVA: 0x5d28654
        public event Action EnableChanged;

        // PORTED_RVA: 0x5d28408
        // PORTED_RVA: 0x5d286f0
        public event Action CellPositionChanged;

        public bool Enable
        {
            // PORTED_RVA: 0x5d2d520
            get => _enable;
            // PORTED_RVA: 0x5d2d528
            set
            {
                if (_enable != value)
                {
                    _enable = value;
                    EnableChanged?.Invoke();
                }
            }
        }

        public int CellIndex
        {
            // PORTED_RVA: 0x5d2d558
            get => _cellIndex;
            // PORTED_RVA: 0x5d2d560
            set
            {
                _cellIndex = value;
                CellPositionChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x5d2d580
        public PipeSelectorLocationViewComponent(SimpleLocationComponentViewDescription description, LocationModelView location)
            : base(description, location)
        {
        }
    }
}
