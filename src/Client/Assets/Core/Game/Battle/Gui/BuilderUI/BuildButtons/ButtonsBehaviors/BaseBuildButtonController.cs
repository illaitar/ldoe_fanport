// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors.BaseBuildButtonController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors
{
    public abstract class BaseBuildButtonController : ControllerBase
    {
        public BuildButtonContainer Container;
        protected GameManager Manager;
        protected List<BuildButtons> CompareStates = new List<BuildButtons>();
        protected BuildButtonsViewModel ViewModel;
        protected BuilderController BuilderController;
        private IAwaiter<bool> _process;

        // PORTED_RVA: 0x4cc0238
        public virtual void Init(GameManager manager, BuilderController builderController, BuildButtonsViewModel viewModel)
        {
            Manager = manager;
            BuilderController = builderController;
            ViewModel = viewModel;
            Container.Button.onClick.AddListener(ButtonClick);
            ViewModel.ButtonsState.Selected += OnButtonsSelected;
        }

        // PORTED_RVA: 0x4cc0390
        private void OnButtonsSelected(Selection<BuildButtonsType> self, BuildButtonsType oldItem, BuildButtonsType newItem)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x4cc0394
        protected void UpdateState()
        {
            if (CompareStates.Contains(ViewModel.ButtonsState.Item.Type) && Check())
            {
                Attach();
            }
            else
            {
                Detach();
            }
        }

        // PORTED_RVA: 0x4cc043c
        protected void Attach()
        {
            Container.RootGo.SetSafeActive(true);
            OnAttach();
        }

        // PORTED_RVA: 0x4cc0494
        protected virtual bool Check() => true;

        // PORTED_RVA: 0x4cc049c
        protected virtual void OnAttach()
        {
        }

        // PORTED_RVA: 0x4cc04a0
        // PORTED_RVA: 0x4cc06e0
        private async void ButtonClick()
        {
            if (_process == null || _process.IsCompleted)
            {
                await (_process = OnButtonClick());
            }
        }

        protected abstract IAwaiter<bool> OnButtonClick();

        // PORTED_RVA: 0x4cc0474
        private void Detach()
        {
            Container.RootGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4cc0548
        public override void Dispose()
        {
            ViewModel.ButtonsState.Selected -= OnButtonsSelected;
            Container.Button.onClick.RemoveListener(ButtonClick);
        }

        // PORTED_RVA: 0x4cc0658
        protected BaseBuildButtonController()
        {
        }
    }
}
