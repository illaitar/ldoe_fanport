// PORTED_CLASS: Assets.Core.Game.Dialogs.Healer.HealerDialogItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Healer.View;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Healer
{
    public class HealerDialogItemController : ControllerBase, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler
    {
        public RectTransform RectTransform;
        public Image Frame;
        public Button Button;
        public Image Image;
        public Sprite CellFrameSprite;
        public Sprite CellSelectedSprite;
        public CanvasGroup CanvasGroup;
        private GameManager _manager;
        private HealerItemView _healerItemView;
        private Selection<HealerDialogItemController> _selection;

        // PORTED_RVA: 0x4ffc88c
        // PORTED_RVA: 0x4ffc894
        public int Index { get; private set; }

        // PORTED_RVA: 0x4ff9cb4
        public void Init(GameManager manager, int index, Selection<HealerDialogItemController> selection)
        {
            Index = index;
            _manager = manager;
            _selection = selection;
            _selection.Selected += OnSelected;
            Button.onClick.AddListener(OnClick);
        }

        // PORTED_RVA: 0x4ffa568
        public void Setup(HealerItemView healerItemView)
        {
            _healerItemView = healerItemView;
            Image.sprite = _manager.LoadManager.GetSprite(_healerItemView.Image);
            Image.SetNativeSize();
        }

        // PORTED_RVA: 0x4ffc89c
        private void OnSelected(Selection<HealerDialogItemController> self, HealerDialogItemController oldItem, HealerDialogItemController newItem)
        {
            Frame.sprite = newItem == this ? CellSelectedSprite : CellFrameSprite;
        }

        // PORTED_RVA: 0x4ffc930
        private void OnClick()
        {
            _selection.Item = this;
        }

        // PORTED_RVA: 0x4ffc984
        void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4ffc9b0
        void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
        {
            if (!CanvasGroup.interactable)
            {
                return;
            }

            string caption = _healerItemView.Name.GetLabel(_manager.Player);
            string description = _healerItemView.Description.GetLabel(_manager.Player);
            Vector3 position = RectTransform.position;
            Vector3 offset = Vector3.up * (RectTransform.rect.height * 0.5f);
            _manager.ModelView.TooltipModelView.ShowTooltip(caption, description, position, offset);
        }

        // PORTED_RVA: 0x4ffcc54
        public override void Dispose()
        {
            Button.onClick.RemoveListener(OnClick);
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
            }
            _selection = null;
        }

        // PORTED_RVA: 0x4ffcd70
        public HealerDialogItemController()
        {
        }
    }
}
