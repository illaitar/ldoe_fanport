// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ExtractionDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Builder.Workbench.View;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using I2.Loc;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class ExtractionDialog : ConversionDialog
    {
        private ExtractionContainer _extractionContainer;
        private FuelWorkbench _fuelWorkbench;

        // PORTED_RVA: 0x503bb80
        public override string DialogId => "extraction";

        // PORTED_RVA: 0x503bbc0
        protected override void OnShow()
        {
            base.OnShow();
            _fuelWorkbench = (FuelWorkbench)_workbench;
            _extractionContainer = (ExtractionContainer)_container;
            IWorkbenchView workbenchView = Manager.References.WorkbenchesView[_workbench.Id];
            InventoryStackView stackView = Manager.References.InventoryStackViews[workbenchView.FurnitureId];
            _extractionContainer.HeadImage.sprite = Manager.LoadManager.GetSprite(stackView.Sprite);
            _extractionContainer.DescriptionText.text = LocalizationManager.GetTermTranslation(stackView.FullDescription);
            UpdateFuelLabel();
        }

        // PORTED_RVA: 0x503c158
        protected override void UpdateCurrentPanel(IWorkbenchView workbenchView)
        {
            _currentPanel = _container.SmallPanel;
            _currentPanel.Root.SetSafeActive(workbenchView.IsSimple);
        }

        // PORTED_RVA: 0x503c238
        protected override void OnAttach()
        {
            Manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
            ((FuelWorkbench)_workbench).InventoriesChanged += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x503c390
        protected override void OnDetach()
        {
            Manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
            ((FuelWorkbench)_workbench).InventoriesChanged -= OnInventoriesChanged;
        }

        // PORTED_RVA: 0x503c4e8
        private void OnInventoriesChanged(IWorkbench workbench)
        {
            UpdateFuelLabel();
        }

        // PORTED_RVA: 0x503c4ec
        private void OnSecondRateTick()
        {
            UpdateFuelLabel();
        }

        // PORTED_RVA: 0x503bf48
        private void UpdateFuelLabel()
        {
            if (_fuelWorkbench.FuelInventories.CheckIsInventoryFull())
            {
                _extractionContainer.FuelTimerState.State = 2;
                return;
            }
            double remaining = _fuelWorkbench.GetFuelMaxTs() - Manager.TsNow.Now;
            if (remaining <= 0.0)
            {
                _extractionContainer.FuelTimerState.State = 0;
                return;
            }
            _extractionContainer.FuelTimerText.text = TextHelper.ParsTime(remaining);
            _extractionContainer.FuelTimerState.State = 1;
        }

        // PORTED_RVA: 0x503c4f0
        public ExtractionDialog()
        {
        }
    }
}
