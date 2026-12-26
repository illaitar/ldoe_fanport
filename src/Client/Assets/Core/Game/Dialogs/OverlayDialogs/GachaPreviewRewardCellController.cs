// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.GachaPreviewRewardCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class GachaPreviewRewardCellController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private Image Image;

        [SerializeField]
        private CustomText _count;

        [SerializeField]
        private StateGroup _rarityState;

        private GachaPreviewRewardCellDescription _cellDescription;
        private RectTransform _rectTransform;
        private GameManager _manager;
        private bool _inited;

        // PORTED_RVA: 0x4f10ffc
        public void Init(GameManager manager, GachaPreviewRewardCellDescription cellDescription)
        {
            _inited = true;
            _rectTransform = (RectTransform)CachedTransform;
            _manager = manager;
            _cellDescription = cellDescription;
            _count.text = cellDescription.Count.ToString();
            _count.gameObject.SetSafeActive(cellDescription.Count > 1);
            DrawIcon(manager, _cellDescription);
            DrawRarity(_cellDescription);
        }

        // PORTED_RVA: 0x4f11384
        private void DrawRarity(GachaPreviewRewardCellDescription cellDescription)
        {
            _rarityState.State = cellDescription.RarityState;
        }

        // PORTED_RVA: 0x4f112a4
        private void DrawIcon(GameManager manager, GachaPreviewRewardCellDescription cellDescription)
        {
            string spriteName = _manager.References.InventoryStackViews.TryGetValue(_cellDescription.StackId, out InventoryStackView stackView)
                ? stackView.Sprite
                : cellDescription.Icon;
            Image.sprite = manager.LoadManager.GetSprite(spriteName);
        }

        // PORTED_RVA: 0x4f113ac
        public void OnPointerDown(PointerEventData eventData)
        {
            if (_inited)
            {
                ShowTooltip();
            }
        }

        // PORTED_RVA: 0x4f11590
        public void OnPointerUp(PointerEventData eventData)
        {
            HideTooltip();
        }

        // PORTED_RVA: 0x4f113bc
        private void ShowTooltip()
        {
            Vector3 position = _rectTransform.position;
            Vector3 offset = Vector3.right * (_rectTransform.rect.width * 0.5f);
            if (_manager.References.InventoryStacks.ContainsKey(_cellDescription.StackId))
            {
                _manager.ModelView.TooltipModelView.ShowStackTooltipByTag(_cellDescription.StackId, position, offset);
            }
            else
            {
                _manager.ModelView.TooltipModelView.ShowTooltip(_cellDescription.TitleTerm, _cellDescription.Description, position, offset);
            }
        }

        // PORTED_RVA: 0x4f11594
        public void HideTooltip()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4f115c0
        public override void Dispose()
        {
            if (_inited)
            {
                _inited = false;
                HideTooltip();
            }
        }
    }
}
