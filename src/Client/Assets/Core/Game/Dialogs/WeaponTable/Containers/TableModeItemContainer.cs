// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.Containers.TableModeItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable.Containers
{
    public class TableModeItemContainer : MonoBehaviour, IElementalAttackModifierContainer
    {
        public GameObject Root;
        public RectTransform RootTransform;
        public Image Icon;
        public GameObject Perk;
        public float OffsetByX;
        public float OffsetByY;
        public float DurationToShow;
        public float MaxPosY;
        public StateGroup StateGroup;
        public StateGroup SelectionStateGroup;
        public StateImage MountStateGroup;

        [SerializeField]
        private GameObject _newPanel;

        [SerializeField]
        private StateElementBase _elementalModifierEnabledState;

        [SerializeField]
        private Image _elementalModifierIcon;

        [SerializeField]
        private UIElementObject _uiElementObject;

        // PORTED_RVA: 0x4dc7304
        public string UiId => _uiElementObject.Id;

        // PORTED_RVA: 0x4dc731c
        public void SetIcon(Sprite sprite)
        {
            Icon.sprite = sprite;
            Icon.SetNativeSize();
        }

        // PORTED_RVA: 0x4dc7354
        public void SetAvailable(ModeCheckResult checkResult)
        {
            Icon.SetAlpha(checkResult == ModeCheckResult.Available ? 1f : 0.3f);
            StateGroup.State = checkResult != ModeCheckResult.Available ? 1 : 0;
        }

        // PORTED_RVA: 0x4dc73ac
        public void ShowNewPanel(bool value)
        {
            _newPanel.SetActive(value);
        }

        // PORTED_RVA: 0x4dc73c8
        public void SetElementalModifierActive(bool isActive)
        {
            if (_elementalModifierEnabledState != null)
            {
                _elementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4dc7464
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (_elementalModifierIcon != null)
            {
                _elementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x4dc74fc
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x4dc7500
        public void ChangeUiId(string id)
        {
            _uiElementObject.ChangeUIId(id);
        }

        // PORTED_RVA: 0x4dc7518
        public TableModeItemContainer()
        {
        }
    }
}
