// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.PriceStackBase
using Assets.Core.Game;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public abstract class PriceStackBase : ControllerBase, IPointerDownHandler, IEventSystemHandler
    {
        [SerializeField]
        protected PriceStackContainer _container;
        protected GameManager _manager;

        protected abstract string CurrentStackId { get; }

        // PORTED_RVA: 0x5144920
        public void Init(GameManager manager)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
        }

        // PORTED_RVA: 0x514495c
        public void Hide()
        {
            if (!InitedController)
            {
                return;
            }
            _container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x5144988
        public void OnPointerDown(PointerEventData eventData)
        {
            if (string.IsNullOrEmpty(CurrentStackId))
            {
                return;
            }
        }

        // PORTED_RVA: 0x51449a4
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
        }

        // PORTED_RVA: 0x5144918
        protected PriceStackBase()
        {
        }
    }
}
