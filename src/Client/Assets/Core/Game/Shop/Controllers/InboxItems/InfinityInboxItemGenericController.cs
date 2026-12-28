// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InfinityInboxItemGenericController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Game.Dialogs.Store.Controllers;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Manager;
using OneP.InfinityScrollView;

namespace Assets.Core.Game.Shop.Controllers.InboxItems
{
    public class InfinityInboxItemGenericController : InfinityBaseItemGeneric<IInboxItemControllerDataProvider>
    {
        private BaseInboxItemController _item;

        // PORTED_RVA: 0x4958510
        public override void Init(IInfinityScrollView infinity, GameManager manager, ICollection collection)
        {
            base.Init(infinity, manager, collection);
            FitWidth();
        }

        // PORTED_RVA: 0x495858c
        public void UpdateStatus()
        {
            if (_item != null && _item.IsInited)
            {
                _item.UpdateStatus();
            }
        }

        // PORTED_RVA: 0x4958620
        public void UpdateLockState()
        {
            if (_item != null && _item.IsInited)
            {
                _item.UpdateLockState();
            }
        }

        // PORTED_RVA: 0x49586b4
        public override void Reload(int index)
        {
            base.Reload(index);
            DisposeCurrentItem();
            if (index < Collection.Count)
            {
                AddItem(Collection[index]);
            }
        }

        // PORTED_RVA: 0x49588dc
        private void AddItem(IInboxItemControllerDataProvider itemDataProvider)
        {
            _item = Manager.CacheManager.Take<BaseInboxItemController>(CacheType.Shop, itemDataProvider.CachedObjectName);
            _item.CachedTransform.SetParent(RectTransform, false);
            _item.Init(Manager, itemDataProvider);
        }

        // PORTED_RVA: 0x4958840
        private void DisposeCurrentItem()
        {
            if (_item != null)
            {
                BaseInboxItemController item = _item;
                _item = null;
                item.Dispose();
            }
        }

        // PORTED_RVA: 0x4958a2c
        public override void Dispose()
        {
            base.Dispose();
            DisposeCurrentItem();
        }

        // PORTED_RVA: 0x4958a48
        public InfinityInboxItemGenericController()
        {
        }
    }
}
