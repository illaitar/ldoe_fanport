// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.Controllers.MessageInboxItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.Views;
using Assets.Core.GameCache;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.Store.Controllers
{
    public class MessageInboxItemController : SinglePoolItemController
    {
        public InboxItemContainer Container;
        private ShopInboxMessageViewDescription _description;

        // PORTED_RVA: 0x4e26644
        // PORTED_RVA: 0x4e266e0
        public event MessageInboxItemHandler Clicked;

        // PORTED_RVA: 0x4e2677c
        // PORTED_RVA: 0x4e2682c
        public event Action<MessageInboxItemController> OnDestroy;

        // PORTED_RVA: 0x4e268dc
        public void Init(GameManager manager, ShopInboxMessageViewDescription description)
        {
            _description = description;
            ManagerInit(manager);
            Container.Button.onClick.AddListener(OnTakeClick);
            Container.NameLocalize.Term = _description.MessageText;
            Container.PrepareTexts();
        }

        // PORTED_RVA: 0x4e26a20
        public override void Prepare()
        {
            base.Prepare();
            Container.ReleaseTexts();
        }

        // PORTED_RVA: 0x4e26a8c
        private void OnTakeClick()
        {
            Clicked?.Invoke(this);
        }

        // PORTED_RVA: 0x4e26aac
        public override void Dispose()
        {
            if (!IsInited)
            {
                return;
            }
            Container.Button.onClick.RemoveListener(OnTakeClick);
            Container.ReleaseTexts();
            OnDestroy?.Invoke(this);
            base.Dispose();
        }

        // PORTED_RVA: 0x4e26b8c
        public MessageInboxItemController()
        {
        }
    }
}
