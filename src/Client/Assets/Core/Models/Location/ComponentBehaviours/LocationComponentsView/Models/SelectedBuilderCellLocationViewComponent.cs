// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.SelectedBuilderCellLocationViewComponent
using System;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models
{
    public class SelectedBuilderCellLocationViewComponent : LocationComponentViewBase<SelectedBuilderCellLocationComponentViewDescription>
    {
        public delegate void CellChangedHandler(int previousValue, int curValue);

        private int _cellIndex;

        // PORTED_RVA: 0x5d2e99c
        // PORTED_RVA: 0x5d2ea38
        public event CellChangedHandler SelectedCellChanged;

        // PORTED_RVA: 0x5d2ead4
        // PORTED_RVA: 0x5d2eb84
        public event Action<bool> DraftChanged;

        // PORTED_RVA: 0x5d2ec34
        // PORTED_RVA: 0x5d2ec3c
        public bool IsDraft { get; private set; }

        // PORTED_RVA: 0x5d2ec44
        // PORTED_RVA: 0x5d2ec4c
        public bool Enabled { get; private set; }

        // PORTED_RVA: 0x5d27c54
        public bool IsSelected => _cellIndex != -1;

        // PORTED_RVA: 0x5d2ec54
        public int SelectedCell => _cellIndex;

        // PORTED_RVA: 0x5d2ec5c
        public SelectedBuilderCellLocationViewComponent(SelectedBuilderCellLocationComponentViewDescription description, LocationModelView locationView)
            : base(description, locationView)
        {
        }

        // PORTED_RVA: 0x5d2ecbc
        public void SetSelected(int previousCell, int cellIndex)
        {
            if (cellIndex >= 0)
            {
                _cellIndex = cellIndex;
                SelectedCellChanged?.Invoke(previousCell, cellIndex);
                CallChanged();
            }
        }

        // PORTED_RVA: 0x5d2ed4c
        public void SetDraft(bool isDraft)
        {
            IsDraft = isDraft;
            DraftChanged?.Invoke(isDraft);
        }

        // PORTED_RVA: 0x5d2ed70
        public void SetEnabled(bool isEnabled)
        {
            Enabled = isEnabled;
        }

        // PORTED_RVA: 0x5d27c64
        public void ClearSelected()
        {
            int previousCell = _cellIndex;
            _cellIndex = -1;
            SelectedCellChanged?.Invoke(previousCell, -1);
            CallChanged();
        }
    }
}
