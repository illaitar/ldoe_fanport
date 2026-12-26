// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class InventoryCellContainer : MonoBehaviour
    {
        public GameObject Root;
        public RectTransform Transform;
        [SpaceAttribute]
        public bool UseNativeSize;
        public Image Icon;
        public Image Background;
        public Image Highlight;
        [SpaceAttribute]
        public Sprite IconDefaultSprite;
        public CustomText DefaultLabel;
        public RectTransform IconTransform;
        [SpaceAttribute]
        public Sprite ActiveSprite;
        public Color ActiveSpriteColor;
        public Sprite BlockedSprite;
        public Color BlockedSpriteColor;
        public Sprite InactiveSprite;
        public Color InactiveSpriteColor;
        public Sprite InactiveSpecialSprite;
        public Color InactiveSpecialSpriteColor;
        public Sprite HighlightSprite;
        public Color HighlightSpriteColor;
        public Sprite DisabledSprite;
        public Color DisabledColor;
        public Vector3 DisabledScale;
        [SpaceAttribute]
        public Image DurabilityBar;
        public Image MaxDurabilityBar;
        public GameObject BrokenDurabilityBar;
        public GameObject DurabilityGo;
        [SpaceAttribute]
        public CustomText CountLabel;
        [HeaderAttribute("Pet properties")]
        public CustomText NameLabel;
        public CustomText RankLabel;
        public CustomText GrowthTimerLabel;
        public Image Grown;
        public Image Gender;
        public RectTransform GenderTransform;
        [HeaderAttribute("Cat properties")]
        public CustomText CatsRank;
        [SpaceAttribute]
        public StateGroup StateGroup;
        [SpaceAttribute]
        public StateElementBase ElementalModifierEnabledState;
        public Image ElementalModifierIcon;
        [SpaceAttribute]
        [SerializeField]
        private List<TagViewSlot> _tagViewSlots;
        private int _curIndex;
        [SpaceAttribute]
        [SerializeField]
        private StateGroup _iconState;
        [SpaceAttribute]
        public StateGameObject CrossIconState;
        public StateElementBase ActiveState;

        // PORTED_RVA: 0x5144294
        public TagViewSlot GetTagViewSlot()
        {
            if (_curIndex >= _tagViewSlots.Count)
            {
                return null;
            }
            return _tagViewSlots[_curIndex++];
        }

        // PORTED_RVA: 0x5144318
        public void ClearSlots()
        {
            foreach (TagViewSlot slot in _tagViewSlots)
            {
                slot.Root.SetSafeActive(false);
            }
            _curIndex = 0;
        }

        // PORTED_RVA: 0x514445c
        public void SetIconAlphaState(bool isTransparent)
        {
            if (ActiveState == null)
            {
                return;
            }
            ActiveState.State = isTransparent ? 1 : 0;
        }

        // PORTED_RVA: 0x51444f8
        public InventoryCellContainer()
        {
            UseNativeSize = true;
            ActiveSpriteColor = Color.white;
            BlockedSpriteColor = Color.white;
            InactiveSpriteColor = Color.white;
            InactiveSpecialSpriteColor = Color.white;
            HighlightSpriteColor = Color.white;
        }
    }
}
