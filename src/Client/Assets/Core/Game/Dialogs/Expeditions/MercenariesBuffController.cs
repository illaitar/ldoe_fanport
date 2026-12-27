// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.MercenariesBuffController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class MercenariesBuffController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Expeditions.MercenaryRoleItemView _buffItem;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _root;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _count;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Manager.ModelViews.TooltipModelView _tooltipModelView;
        private global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryBuffDescription _description;
        // PORTED_RVA: 0x5190160
        public void Init(global::Assets.Core.Manager.GameManager gameManager)
        {
            _manager = gameManager;
            _tooltipModelView = _manager.ModelView.TooltipModelView;
            Attach();
        }

        // PORTED_RVA: 0x5190280
        public void SetBuff(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryBuffDescription description)
        {
            _description = description;
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_root, true);
            _buffItem.UpdateData(_manager.LoadManager.GetSprite(_description.Icon));
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_count.gameObject, description.Count > 0);
            if (description.Count > 0)
            {
                _count.text = description.Count.ToString();
            }
        }

        // PORTED_RVA: 0x5190384
        public void Hide()
        {
            _description = null;
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_root, false);
        }

        // PORTED_RVA: 0x51903b0
        private void ShowTooltip()
        {
            if (_description == null)
            {
                return;
            }

            global::UnityEngine.RectTransform rect = (global::UnityEngine.RectTransform)_buffItem.transform;
            _tooltipModelView.ShowTooltip(
                _description.Name,
                _description.Description,
                rect.position + new global::UnityEngine.Vector3(0f, 0f, -10f),
                rect.rect.width * 0.5f * global::UnityEngine.Vector3.up);
        }

        // PORTED_RVA: 0x5190510
        private void HideTooltip()
        {
            if (_description == null)
            {
                return;
            }

            _tooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x51901b0
        private void Attach()
        {
            _buffItem.OnPointerDownEvent += ShowTooltip;
            _buffItem.OnPointerUpEvent += HideTooltip;
        }

        // PORTED_RVA: 0x519066c
        private void Detach()
        {
            _buffItem.OnPointerDownEvent -= ShowTooltip;
            _buffItem.OnPointerUpEvent -= HideTooltip;
        }

        // PORTED_RVA: 0x5190874
        public void Clear()
        {
            _tooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x519088c
        public void Dispose()
        {
            _tooltipModelView.HideTooltip();
            Detach();
            _buffItem.Dispose();
        }

        // PORTED_RVA: 0x5190904
        public MercenariesBuffController() { }
    }
}
