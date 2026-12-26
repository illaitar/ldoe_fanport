// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.AutoPassingRewardCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public class AutoPassingRewardCellController : ControllerBase, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IElementalAttackModifierContainer
    {
        [Space]
        public GameObject Root;
        public RectTransform Rect;

        [Space]
        public Image Icon;
        public CustomText Count;
        public Animation Animation;
        public GameObject SelectionGo;

        [Space]
        [SerializeField]
        private StateElementBase _elementalModifierEnabledState;

        [SerializeField]
        private Image _elementalModifierIcon;

        private const string _simpleKey = "CellAutopassing_Glowing";
        private const string _rareKey = "CellAutopassing_Glowing_Rare";
        private const string _extraRareKey = "CellAutopassing_Glowing_ExtraRare";

        private GameManager _manager;
        private double _time;
        private string _stackId;

        // PORTED_RVA: 0x4ffe58c
        // PORTED_RVA: 0x4ffe594
        public AutoPassingMergedCell Cell { get; private set; }

        // PORTED_RVA: 0x4ffe59c
        // PORTED_RVA: 0x4ffe5a4
        public bool IsEmpty { get; private set; }

        // PORTED_RVA: 0x4ffe5b4
        // PORTED_RVA: 0x4ffe5bc
        public bool IsSelected { get; private set; }

        // PORTED_RVA: 0x4ffe5a4
        public void Init(GameManager manager, string stackId, AutoPassingMergedCell cell)
        {
            _manager = manager;
            _stackId = stackId;
            Cell = cell;
            Icon.sprite = _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[_stackId].Sprite);
            Icon.SetNativeSize();
            WeaponStackSlotsHelper.GetElementalAttackViewDescription(_manager.References, _stackId)
                .Draw(this, _manager.LoadManager.GetSprite);
            Count.enabled = Cell.Count > 1;
            Count.text = Cell.Count.ToString();
            IsEmpty = false;
            IsSelected = true;
            Root.SetSafeActive(false);
            SelectionGo.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4ffe828
        public void Animate()
        {
            Root.SetSafeActive(!IsEmpty);
            if (IsEmpty)
            {
                return;
            }
            switch (Cell.CellType)
            {
                case AutoPassingCellType.ExtraRare:
                    Animation.Play(_extraRareKey);
                    break;
                case AutoPassingCellType.Rare:
                    Animation.Play(_rareKey);
                    break;
                case AutoPassingCellType.Simple:
                    Animation.Play(_simpleKey);
                    break;
            }
        }

        // PORTED_RVA: 0x4ffe908
        public void OnPointerClick(PointerEventData eventData)
        {
            if (_time <= _manager.TsNow.Now)
            {
                return;
            }
            IsSelected = !IsSelected;
            SelectionGo.SetSafeActive(IsSelected);
        }

        // PORTED_RVA: 0x4ffe9fc
        public void OnPointerDown(PointerEventData eventData)
        {
            _time = _manager.TsNow.Now + 0.2f;
            float height = Rect.rect.height;
            _manager.ModelView.TooltipModelView.ShowStackTooltipByTag(
                _stackId,
                transform.position,
                Vector3.up * (height * 0.5f));
        }

        // PORTED_RVA: 0x4ffeb98
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4ffebc4
        public override void Dispose()
        {
            IsEmpty = true;
            IsSelected = false;
            Count.enabled = false;
            Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4ffec00
        public void SetElementalModifierActive(bool isActive)
        {
            if (_elementalModifierEnabledState != null)
            {
                _elementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4ffec9c
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (_elementalModifierIcon != null)
            {
                _elementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x4ffed34
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x4ffed38
        public AutoPassingRewardCellController()
        {
        }
    }
}
