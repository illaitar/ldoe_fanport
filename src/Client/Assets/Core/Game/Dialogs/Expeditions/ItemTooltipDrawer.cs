// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ItemTooltipDrawer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public sealed class ItemTooltipDrawer : global::Assets.Core.Game.ControllerBase, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerDownHandler
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _rect;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _root;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _image;
        private global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.IItemTooltipDescription _description;
        private global::Assets.Core.Manager.ModelViews.TooltipModelView _tooltipModelView;
        // PORTED_RVA: 0x518c8a4
        public void Init(global::Assets.Core.Manager.GameManager gameManager, global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.IItemTooltipDescription description)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _description = description;
            _tooltipModelView = gameManager.ModelView.TooltipModelView;
            _image.sprite = gameManager.LoadManager.GetSprite(_description.IconId);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_root, true);
        }

        // PORTED_RVA: 0x518fef4
        public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _tooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x518ff0c
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!InitedController)
            {
                return;
            }

            _tooltipModelView.ShowTranslatedTooltip(
                _description.GetNameText(),
                _description.GetDescriptionText(),
                _rect.position,
                _rect.rect.height * 0.5f * global::UnityEngine.Vector2.up);
        }

        // PORTED_RVA: 0x5190110
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _tooltipModelView.HideTooltip();
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_root, false);
        }

        // PORTED_RVA: 0x5190158
        public ItemTooltipDrawer() { }
    }
}
