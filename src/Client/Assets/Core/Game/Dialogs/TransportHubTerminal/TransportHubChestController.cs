// PORTED_CLASS: Assets.Core.Game.Dialogs.TransportHubTerminal.TransportHubChestController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Extensions;

namespace Assets.Core.Game.Dialogs.TransportHubTerminal
{
    public class TransportHubChestController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly TransportHubChestContainer _container;
        private readonly Selection<TransportHubChestDescription> _selection;

        // PORTED_RVA: 0x4dcfd28
        public TransportHubChestDescription Description { get; }

        // PORTED_RVA: 0x4dcfd30
        public TransportHubChestController(
            GameManager manager,
            TransportHubChestDescription description,
            TransportHubChestContainer container,
            Selection<TransportHubChestDescription> chestSelection)
        {
            _manager = manager;
            Description = description;
            _container = container;
            _selection = chestSelection;
        }

        // PORTED_RVA: 0x4dcfda4
        protected override void OnActivate()
        {
            _container.Root.SetSafeActive(true);
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x4dcfddc
        private void UpdateView()
        {
            bool unlocked = Description.UnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            _container.SetActiveState(unlocked);
            _container.SetImageSprite(_manager.LoadManager.GetSprite(Description.Icon));
        }

        // PORTED_RVA: 0x4dcff30
        private void Attach()
        {
            _container.Button.onClick.AddListener(OnClick);
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x4dd0040
        private void Detach()
        {
            _container.Button.onClick.RemoveListener(OnClick);
            _selection.Selected -= OnSelected;
        }

        // PORTED_RVA: 0x4dd0150
        private void OnSelected(
            Selection<TransportHubChestDescription> self,
            TransportHubChestDescription olditem,
            TransportHubChestDescription newitem)
        {
            _container.SelectionGO.SetSafeActive(Description == newitem);
        }

        // PORTED_RVA: 0x4dd0178
        private void OnClick()
        {
            _selection.Item = Description;
        }

        // PORTED_RVA: 0x4dd01cc
        protected override void OnDeactivate()
        {
            Detach();
            _container.Root.SetSafeActive(true);
        }
    }
}
