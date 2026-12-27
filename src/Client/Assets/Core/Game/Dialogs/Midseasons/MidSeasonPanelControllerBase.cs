// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.MidSeasonPanelControllerBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Midseasons
{
    public abstract class MidSeasonPanelControllerBase : MonoBehaviour
    {
        protected GameManager _manager;
        protected string _dialogId;
        protected bool _inited;
        protected bool _showed;

        // PORTED_RVA: 0x4fbea9c
        public void Init(GameManager manager, string dialogId)
        {
            if (_inited)
            {
                return;
            }

            _inited = true;
            _manager = manager;
            _dialogId = dialogId;
            OnInit();
        }

        // PORTED_RVA: 0x4fbeaf0
        public void Show(MidSeasonViewDescription description)
        {
            if (!_inited || _showed)
            {
                return;
            }

            _showed = true;
            OnShow(description);
        }

        // PORTED_RVA: 0x4fbeb18
        public void Hide()
        {
            if (!_inited || !_showed)
            {
                return;
            }

            _showed = false;
            OnHide();
        }

        protected abstract void OnShow(MidSeasonViewDescription description);
        protected abstract void OnHide();
        protected abstract void OnInit();
        protected abstract void OnDispose();

        // PORTED_RVA: 0x4fbeb3c
        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }

            _inited = false;
            OnDispose();
        }

        // PORTED_RVA: 0x4fbe56c
        protected MidSeasonPanelControllerBase()
        {
        }
    }
}
