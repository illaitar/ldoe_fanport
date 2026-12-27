// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.MercenaryRoleController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class MercenaryRoleController : MonoBehaviour
    {
        [SerializeField]
        private MercenaryRoleItemView _roleItem;
        private GameManager _manager;
        private TooltipModelView _tooltipModelView;
        private NewMercenaryRoleDescription _description;

        // PORTED_RVA: 0x5194ce4
        public void Init(GameManager gameManager)
        {
            _manager = gameManager;
            _tooltipModelView = _manager.ModelView.TooltipModelView;
            Attach();
        }

        // PORTED_RVA: 0x5195518
        public void SetRole(NewMercenaryRoleDescription description)
        {
            _description = description;
            _roleItem.UpdateData(_manager.LoadManager.GetSprite(_description.Icon));
        }

        // PORTED_RVA: 0x51959f4
        private void ShowTooltip()
        {
            if (_description == null)
            {
                return;
            }

            if (_roleItem.transform is RectTransform rt)
            {
                Vector3 position = rt.position;
                Vector3 offset = Vector3.up * (rt.rect.height * 0.5f);
                _tooltipModelView.ShowTooltip(_description.Name, _description.Description, position, offset);
            }
        }

        // PORTED_RVA: 0x5195b4c
        private void HideTooltip()
        {
            if (_description == null)
            {
                return;
            }

            _tooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5195924
        private void Attach()
        {
            _roleItem.OnPointerDownEvent += ShowTooltip;
            _roleItem.OnPointerUpEvent += HideTooltip;
        }

        // PORTED_RVA: 0x5195b70
        private void Detach()
        {
            _roleItem.OnPointerDownEvent -= ShowTooltip;
            _roleItem.OnPointerUpEvent -= HideTooltip;
        }

        // PORTED_RVA: 0x5195500
        public void Clear()
        {
            _tooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x51958cc
        public void Dispose()
        {
            _tooltipModelView.HideTooltip();
            Detach();
            _roleItem.Dispose();
        }

        // PORTED_RVA: 0x5195c40
        public MercenaryRoleController()
        {
        }
    }
}
