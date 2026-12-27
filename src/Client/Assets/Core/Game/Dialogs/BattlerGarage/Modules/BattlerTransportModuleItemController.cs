// PORTED_CLASS: Assets.Core.Game.Dialogs.BattlerGarage.Modules.BattlerTransportModuleItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.BattlerGarage.Modules
{
    public class BattlerTransportModuleItemController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private BattlerTransportModuleItemContainer _container;
        private GameManager _manager;
        private BattlerTransportModuleDescription _description;
        private bool _moduleUnlocked;

        // PORTED_RVA: 0x52b0928
        public void Init(GameManager manager)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _manager.Player.NewMercenaries.TransportUpdated += OnTransportUpdated;
        }

        // PORTED_RVA: 0x52b09fc
        private void OnTransportUpdated()
        {
            if (_moduleUnlocked || _description == null)
            {
                return;
            }

            _moduleUnlocked = _description.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            if (_moduleUnlocked)
            {
                _container.ModuleState.State = 2;
            }
        }

        // PORTED_RVA: 0x52b0b30
        public void ShowLockedState()
        {
            _container.ModuleState.State = 0;
            _description = null;
        }

        // PORTED_RVA: 0x52b0b70
        public void UpdateDescription(BattlerTransportModuleDescription description)
        {
            _description = description;
            _moduleUnlocked = _description.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            UpdateView();
        }

        // PORTED_RVA: 0x52b0c8c
        private void UpdateView()
        {
            _container.Icon.sprite = _manager.LoadManager.GetSprite(_description.Icon);
            _container.ModuleState.State = _moduleUnlocked ? 2 : 0;
        }

        // PORTED_RVA: 0x52b0d0c
        public void OnPointerDown(PointerEventData eventData)
        {
            if (_description == null || !_moduleUnlocked)
            {
                return;
            }

            _manager.ModelView.TooltipModelView.ShowTooltip(
                _description.Name,
                _description.Description,
                _container.Rect.position,
                Vector3.up * (_container.Rect.rect.height * 0.5f));
        }

        // PORTED_RVA: 0x52b0e4c
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x52b0e78
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _manager.Player.NewMercenaries.TransportUpdated -= OnTransportUpdated;
            _manager.ModelView.TooltipModelView.HideTooltip();
        }
    }
}
