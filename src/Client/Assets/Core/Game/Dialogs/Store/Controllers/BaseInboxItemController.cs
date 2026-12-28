// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.Controllers.BaseInboxItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.GameCache;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.Store.Controllers
{
    public abstract class BaseInboxItemController : SinglePoolItemController
    {
        public InboxItemContainer Container;
        private IInboxItemControllerDataProvider _itemDataProvider;
        private string _useButtonTermBase;

        // PORTED_RVA: 0x4e2194c
        // PORTED_RVA: 0x4e219fc
        public event Action<BaseInboxItemController> OnDestroy;

        // PORTED_RVA: 0x4e21aac
        public virtual void Init(GameManager manager, IInboxItemControllerDataProvider itemDataProvider)
        {
            _itemDataProvider = itemDataProvider;
            ManagerInit(manager);
            Container.PrepareTexts();
            Container.SetNewState(itemDataProvider.IsNew);
            SetDefaultState();
            UpdateLockState();
            InitUseButtonText(Container, ref _useButtonTermBase);
            Container.Button.onClick.AddListener(OnTakeClick);
            Container.ChangeUIId("tutorial_inbox_take_" + itemDataProvider.ItemId + "_button");
            if (Container.TooltipController != null)
            {
                Container.TooltipController.Init(manager, itemDataProvider);
            }
        }

        // PORTED_RVA: 0x4e21e9c
        public override void Prepare()
        {
            base.Prepare();
            Container.ReleaseTexts();
        }

        public abstract void UpdateLockState();

        // PORTED_RVA: 0x4e21d7c
        private void SetDefaultState()
        {
            if (Container.RestTimeLabel != null)
            {
                Container.RestTimeLabel.gameObject.SetActive(false);
            }
            Container.Button.interactable = true;
        }

        // PORTED_RVA: 0x4e21e30
        private void InitUseButtonText(InboxItemContainer container, ref string useButtonTermBase)
        {
            if (string.IsNullOrEmpty(useButtonTermBase))
            {
                useButtonTermBase = container.ButtonLocalize.Term;
            }
            Container.ButtonLocalize.SetTerm(useButtonTermBase);
        }

        // PORTED_RVA: 0x4e21ec4
        private void OnTakeClick()
        {
            CrashlyticsManager.TryToTakeItemLog(_itemDataProvider);
            TakeItem();
        }

        public abstract void UpdateStatus();
        protected abstract void TakeItem();
        protected abstract void OnDispose();

        // PORTED_RVA: 0x4e21f34
        public override void Dispose()
        {
            if (!IsInited)
            {
                return;
            }
            OnDispose();
            _itemDataProvider = null;
            Container.Button.onClick.RemoveListener(OnTakeClick);
            Container.ReleaseTexts();
            if (Container.LabelNotifyController != null)
            {
                Container.LabelNotifyController.Dispose();
            }
            OnDestroy?.Invoke(this);
            base.Dispose();
        }

        // PORTED_RVA: 0x4e220a0
        protected BaseInboxItemController()
        {
        }
    }
}
