// PORTED_CLASS: Assets.Core.Game.Dialogs.ActionStackPayItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class ActionStackPayItemController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        private const string EnoughStr = "<color=#FFFFFF>{0}</color>/{1}";
        private const string NotEnoughStr = "<color=#c83223>{0}</color>/{1}";

        [Space]
        public GameObject Root;
        public RectTransform RootTransform;
        [Space]
        public Image Image;
        public CustomText ProgressText;

        private GameManager _manager;
        private ActionPayItemParams _params;

        // PORTED_RVA: 0x4d1b73c
        public void Init(GameManager manager, ActionPayItemParams payItemParams)
        {
            if (!InitedController)
            {
                _manager = manager;
                _params = payItemParams;
                UpdateView();
                CallInited();
            }
        }

        // PORTED_RVA: 0x4d1b798
        public void UpdateView()
        {
            Image.sprite = _manager.LoadManager.GetSprite(_params.SpriteId);
            Image.SetNativeSize();
            string format = _params.CurrentAmount >= _params.PriceAmount ? EnoughStr : NotEnoughStr;
            ProgressText.text = string.Format(format, _params.CurrentAmount, _params.PriceAmount);
            Root.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4d1b8c8
        public void OnPointerDown(PointerEventData eventData)
        {
            if (InitedController)
            {
                _manager.ModelView.TooltipModelView.ShowTooltip(_params.Name, _params.Description, RootTransform.position, Vector3.zero, true);
            }
        }

        // PORTED_RVA: 0x4d1b9ac
        public void OnPointerUp(PointerEventData eventData)
        {
            if (InitedController)
            {
                _manager.ModelView.TooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x4d1b9e8
        public override void Dispose()
        {
            Root.SetSafeActive(false);
            if (InitedController)
            {
                CallDisposed();
            }
        }

        // PORTED_RVA: 0x4d1ba20
        public ActionStackPayItemController()
        {
        }
    }
}
