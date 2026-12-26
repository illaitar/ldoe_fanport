// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieContractsEffect
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts
{
    public class ZombieContractsEffect : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [Space]
        public CanvasGroup Group;

        [Space]
        public Image Icon;

        private string _caption;
        private string _description;
        private GameManager _manager;

        // PORTED_RVA: 0x4f1fac0
        public void Init(GameManager manager, string sprite, string caption, string description)
        {
            _manager = manager;
            _caption = LocalizationManager.GetTermTranslation(caption, true);
            _description = LocalizationManager.GetTermTranslation(description, true);
            Icon.sprite = _manager.LoadManager.GetSprite(sprite);
            Icon.enabled = true;
            Group.alpha = 1f;
            Group.blocksRaycasts = true;
            CallInited();
        }

        // PORTED_RVA: 0x4f1fc38
        public void OnPointerDown(PointerEventData eventData)
        {
            if (_manager != null)
            {
                _manager.ModelView.TooltipModelView.ShowTranslatedTooltip(_caption, _description, CachedTransform.position, Vector3.up * 25f);
            }
        }

        // PORTED_RVA: 0x4f1fd84
        public void OnPointerUp(PointerEventData eventData)
        {
            if (_manager != null)
            {
                _manager.ModelView.TooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x4f1fe18
        public override void Dispose()
        {
            CallDisposed();
            Group.alpha = 0.4f;
            Group.blocksRaycasts = false;
            Icon.enabled = false;
        }

        // PORTED_RVA: 0x4f1fe70
        public ZombieContractsEffect()
        {
        }
    }
}
