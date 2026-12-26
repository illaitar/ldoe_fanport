// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieCatchingContracts.ZombieCatchingContractItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieCatchingContracts.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.ZombieContracts.Descriptions;
using Assets.Core.Models.ZombieContracts.ZombieCatchingContracts;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieCatchingContracts
{
    public class ZombieCatchingContractItem : ZombieContractItemBase<ZombieCatchingContractModel>
    {
        // PORTED_RVA: 0x4f250a4
        public ZombieCatchingContractItem(
            GameManager manager,
            ZombieCatchingContractsDialogViewDescription description,
            ZombieContractItemContainer container,
            Selection<ZombieCatchingContractModel> selection,
            ZombieCatchingContractModel model)
            : base(manager, description, container, selection, model)
        {
        }

        // PORTED_RVA: 0x4f2512c
        public override void Init(string countResourceId, bool animate)
        {
            base.Init(countResourceId, animate);
            _container.RewardIconGo.SetActive(false);
        }

        // PORTED_RVA: 0x4f251a8
        protected override ZombieContractViewDescription GetViewDescription()
        {
            return _manager.References.ZombieCatchingContractsView[Model.GetDescription().Id];
        }

        // PORTED_RVA: 0x4f25238
        protected override bool CheckCompleted()
        {
            return Model.Completed;
        }

        // PORTED_RVA: 0x4f25280
        public override void UpdateContract(ZombieCatchingContractModel contractModel)
        {
            base.UpdateContract(contractModel);
            _container.Group.interactable = (contractModel == null || Model == contractModel) && !Model.Completed;
            _container.Group.alpha = _container.Group.interactable ? 1f : 0.5f;
        }
    }
}
