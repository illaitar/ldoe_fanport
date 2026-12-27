// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.Controllers.InboxHybridGachaItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementContainer;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Shop.View;
using Extensions;
using LdoeClient.Models.Gacha;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Store.Controllers
{
    public class InboxHybridGachaItemController : BaseInboxItemController
    {
        private const string _defaultStoreMaterial = "material_Store";
        private IShopInboxItem _inboxItem;
        private IInboxItemLogic _currentLogic;
        private IGachaModel _gacha;

        // PORTED_RVA: 0x4e220a8
        public override void Init(GameManager manager, IInboxItemControllerDataProvider itemDataProvider)
        {
            base.Init(manager, itemDataProvider);
            _inboxItem = ((InboxItemControllerDataProvider)itemDataProvider).Item;
            _gacha = manager.SyncGameManager.Models.UserModel.GachasModel[_inboxItem.Description.StackId];
            ShopInboxItemViewDescription itemViewDescription = Manager.References.ShopInboxItemsViewDescriptions[_inboxItem.Description.Id];
            Container.AmountLabel.enabled = itemViewDescription.ShowAmount;
            ShopInboxItemGroupDescription groupDescription = Manager.References.ShopInboxItemsDescription.Groups[_inboxItem.Description.GroupId];
            _currentLogic = FactoryManager.Factory.Build<IInboxItemLogic>(groupDescription.Type, Manager, _inboxItem, Container);
            _currentLogic.Draw();
            Container.TimeLabel.gameObject.SetActive(true);
            UpdateIconMaterial(itemViewDescription);
            UpdateItemAmount();
            UpdateTimeLabel();
            _gacha.AmountChanged += OnAmountChanged;
            _gacha.ExpiringTsChanged += OnExpiringTsChanged;
        }

        // PORTED_RVA: 0x4e22e78
        public override void Prepare()
        {
            base.Prepare();
            if (Container.SlotsLabel != null)
            {
                Container.SlotsLabel.text = string.Empty;
            }
        }

        // PORTED_RVA: 0x4e22f28
        public override void UpdateLockState()
        {
            if (Container.LockStateGroup != null)
            {
                Container.LockStateGroup.State = CheckExternalRequirement() ? 0 : 1;
            }
        }

        // PORTED_RVA: 0x4e2286c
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

        // PORTED_RVA: 0x4e2327c
        protected override void TakeItem()
        {
            _currentLogic.OpenDialog();
        }

        // PORTED_RVA: 0x4e22fd4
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

        // PORTED_RVA: 0x4e22a18
        private void UpdateItemAmount()
        {
            Container.AmountLabel.text = _gacha.Amount > _inboxItem.GroupDescription.MaxAmount
                ? string.Format("x{0}+", _inboxItem.GroupDescription.MaxAmount)
                : string.Format("x{0}", _gacha.Amount);
        }

        // PORTED_RVA: 0x4e23320
        public override void UpdateStatus()
        {
            _inboxItem.Update(Manager.Player);
            _currentLogic.UpdateStatus();
        }

        // PORTED_RVA: 0x4e23454
        private void OnAmountChanged(string id, int oldValue, int newValue)
        {
            UpdateItemAmount();
        }

        // PORTED_RVA: 0x4e23458
        private void OnExpiringTsChanged(string id, long oldvalue, long newvalue)
        {
            UpdateTimeLabel();
        }

        // PORTED_RVA: 0x4e22cd8
        private void UpdateTimeLabel()
        {
            Container.TimeLabel.text = TextHelper.ParsTime(_gacha.ExpiringTs * 0.001 - Manager.TsNow.Now);
        }

        // PORTED_RVA: 0x4e2345c
        protected override void OnDispose()
        {
            _gacha.AmountChanged -= OnAmountChanged;
            _gacha.ExpiringTsChanged -= OnExpiringTsChanged;
            _currentLogic?.Dispose();
        }

        // PORTED_RVA: 0x4e23690
        public InboxHybridGachaItemController()
        {
        }
    }
}
