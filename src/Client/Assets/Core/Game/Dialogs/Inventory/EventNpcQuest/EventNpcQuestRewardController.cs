// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventNpcQuest.EventNpcQuestRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.EventNpcQuest.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.EventNpcQuest
{
    public class EventNpcQuestRewardController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler, IElementalAttackModifierContainer
    {
        [Space]
        public RectTransform RectTransform;
        [Space]
        public Image Icon;
        public CustomText CountLabel;
        [Space]
        public StateImage Background;
        [Space]
        [SerializeField]
        private StateElementBase _elementalModifierEnabledState;
        [SerializeField]
        private Image _elementalModifierIcon;
        private bool _isSelectable;
        private GameManager _manager;
        private EventNpcQuestRewardViewDescription _viewDescription;
        private Selection<EventNpcQuestRewardViewDescription> _selection;

        // PORTED_RVA: 0x50e020c
        public void Init(GameManager manager, EventNpcQuestRewardViewDescription viewDescription, Selection<EventNpcQuestRewardViewDescription> selection, bool isSelectable)
        {
            _manager = manager;
            _selection = selection;
            _isSelectable = isSelectable;
            _viewDescription = viewDescription;
            _selection.Selected += OnSelected;
            CountLabel.text = _viewDescription.Count.ToString();
            Icon.sprite = _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[_viewDescription.StackId].Sprite);
            Icon.SetNativeSize();
            WeaponStackSlotsHelper.GetElementalAttackViewDescription(_manager.References, _viewDescription.StackId).Draw(this, _manager.LoadManager.GetSprite);
        }

        // PORTED_RVA: 0x50e0fd4
        private void OnSelected(Selection<EventNpcQuestRewardViewDescription> self, EventNpcQuestRewardViewDescription oldItem, EventNpcQuestRewardViewDescription newItem)
        {
            Background.State = _viewDescription == newItem ? 1 : 0;
        }

        // PORTED_RVA: 0x50e1000
        public void OnPointerDown(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.ShowStackTooltipByTag(
                _viewDescription.StackId,
                RectTransform.position,
                Vector3.up * RectTransform.rect.height * 0.5f);
        }

        // PORTED_RVA: 0x50e1110
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x50e113c
        public void OnPointerClick(PointerEventData eventData)
        {
            if (_isSelectable)
            {
                _selection.Item = _viewDescription;
            }
        }

        // PORTED_RVA: 0x50e11a4
        public override void Dispose()
        {
            _selection.Selected -= OnSelected;
        }

        // PORTED_RVA: 0x50e1248
        public void SetElementalModifierActive(bool isActive)
        {
            if (_elementalModifierEnabledState != null)
            {
                _elementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x50e12e4
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (_elementalModifierIcon != null)
            {
                _elementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x50e137c
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x50e1380
        public EventNpcQuestRewardController()
        {
        }
    }
}
