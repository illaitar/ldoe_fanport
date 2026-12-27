// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.Controllers.InboxItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementContainer;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Shop.View;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Store.Controllers
{
    public class InboxItemController : BaseInboxItemController
    {
        private const string _defaultStoreMaterial = "material_Store";
        private IShopInboxItem _inboxItem;
        private IInboxItemLogic _currentLogic;

        // PORTED_RVA: 0x4e23698
        public override void Init(GameManager manager, IInboxItemControllerDataProvider itemDataProvider)
        {
            base.Init(manager, itemDataProvider);
            _inboxItem = ((InboxItemControllerDataProvider)itemDataProvider).Item;
            _inboxItem.Changed += InboxItemOnChanged;
            ShopInboxItemViewDescription itemViewDescription = Manager.References.ShopInboxItemsViewDescriptions[_inboxItem.Description.Id];
            Container.AmountLabel.enabled = itemViewDescription.ShowAmount;
            ShopInboxItemGroupDescription groupDescription = Manager.References.ShopInboxItemsDescription.Groups[_inboxItem.Description.GroupId];
            _currentLogic = FactoryManager.Factory.Build<IInboxItemLogic>(groupDescription.Type, Manager, _inboxItem, Container);
            _currentLogic.Draw();
            UpdateIconMaterial(itemViewDescription);
            Container.SetRank(GetRank());
        }

        // PORTED_RVA: 0x4e23f60
        public override void Prepare()
        {
            base.Prepare();
            if (Container.SlotsLabel != null)
            {
                Container.SlotsLabel.text = string.Empty;
            }
        }

        // PORTED_RVA: 0x4e24010
        public override void UpdateLockState()
        {
            if (Container.LockStateGroup != null)
            {
                Container.LockStateGroup.State = CheckExternalRequirement() ? 0 : 1;
            }
        }

        // PORTED_RVA: 0x4e23b80
        private void UpdateIconMaterial(ShopInboxItemViewDescription itemViewDescription)
        {
            if (itemViewDescription.IsNullMaterial)
            {
                Container.Icon.material = null;
            }
            else if (Container.Icon.material == null || Container.Icon.material == Container.Icon.defaultMaterial)
            {
                Container.Icon.material = Manager.LoadManager.GetLoader(LoaderType.Shop).Get<Material>(_defaultStoreMaterial);
            }
        }

        // PORTED_RVA: 0x4e24364
        protected override void TakeItem()
        {
            _currentLogic.OpenDialog();
        }

        // PORTED_RVA: 0x4e240bc
        private bool CheckExternalRequirement()
        {
            OverlayDialogDescription dialogDescription = Manager.References.OverlayDialogs["inbox_item"];
            IRequirementContainer requirementContainer = Manager.References.Requirements[dialogDescription.Params.GetString("get_item_requirement_id", "")];
            IRequirement requirement = requirementContainer.Requirement;
            Arguments arguments = new Arguments();
            arguments.AddEntity("player", Manager.Player);
            arguments.AddEntity("location", Manager.EntityContext.Location);
            return requirement.Check(Manager.Player, arguments);
        }

        // PORTED_RVA: 0x4e24408
        private void InboxItemOnChanged(IShopInboxItem item, int oldValue, int newValue)
        {
            Container.AmountLabel.text = _inboxItem.Count > _inboxItem.GroupDescription.MaxAmount
                ? string.Format("x{0}+", _inboxItem.GroupDescription.MaxAmount)
                : "x" + _inboxItem.Count;
        }

        // PORTED_RVA: 0x4e23d2c
        private int GetRank()
        {
            string stackId = _inboxItem.Description.StackId;
            InventoryStackDescription stackDescription = Manager.References.InventoryStacks[stackId];
            InventoryStackView stackView = Manager.References.InventoryStackViews[stackId];
            if (stackView.ShowRank && stackDescription is PetBoxInventoryStackDescription petBoxDescription)
            {
                return (int)petBoxDescription.RankAmount.Generate(Manager.Player) + 1;
            }
            return 0;
        }

        // PORTED_RVA: 0x4e246b4
        private void SetElementalModifier()
        {
            string stackId = _inboxItem.Description.StackId;
            IElementalAttackViewDescription elementalView = WeaponStackSlotsHelper.GetElementalAttackViewDescription(Manager.References, stackId);
            elementalView.Draw(Container, Manager.LoadManager.GetSprite);
        }

        // PORTED_RVA: 0x4e2485c
        public override void UpdateStatus()
        {
            _inboxItem.Update(Manager.Player);
            _currentLogic.UpdateStatus();
        }

        // PORTED_RVA: 0x4e24990
        protected override void OnDispose()
        {
            _inboxItem.Changed -= InboxItemOnChanged;
            _currentLogic?.Dispose();
        }

        // PORTED_RVA: 0x4e24b0c
        public InboxItemController()
        {
        }
    }
}
