// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.Containers.InboxItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.Dialogs.Store.Controllers.InboxTooltip;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Store.Containers
{
    public class InboxItemContainer : MonoBehaviour, IElementalAttackModifierContainer
    {
        [Space]
        public GameObject Root;
        [Space]
        public Image Icon;
        public CustomText AmountLabel;
        public CustomText NameLabel;
        public Localize NameLocalize;
        public Button Button;
        public CustomText TimeLabel;
        public CustomText RestTimeLabel;
        public CustomText SlotsLabel;
        public StateGroup LockStateGroup;
        public Localize ButtonLocalize;
        public CustomText ButtonText;
        public GameObject LoadingGameObject;
        public StateGameObject IsNewState;
        public StateElementBase ElementalModifierEnabledState;
        public Image ElementalModifierIcon;
        public InboxItemTooltipController TooltipController;
        [Header("Cat properties")]
        public CustomText CatsRank;
        [SerializeField]
        private StateGroup _rank;
        [Space]
        public LabelNotifyController LabelNotifyController;
        public UIElementObject _uIElementObject;

        // PORTED_RVA: 0x4e28054
        public void ChangeUIId(string newId)
        {
            if (_uIElementObject != null)
            {
                _uIElementObject.ChangeUIId(newId);
            }
        }

        // PORTED_RVA: 0x4e269d8
        public void PrepareTexts()
        {
            AmountLabel.PrepareIfNotNull();
            NameLabel.PrepareIfNotNull();
            TimeLabel.PrepareIfNotNull();
            RestTimeLabel.PrepareIfNotNull();
            SlotsLabel.PrepareIfNotNull();
        }

        // PORTED_RVA: 0x4e26a44
        public void ReleaseTexts()
        {
            AmountLabel.ReleaseIfNotNull();
            NameLabel.ReleaseIfNotNull();
            TimeLabel.ReleaseIfNotNull();
            RestTimeLabel.ReleaseIfNotNull();
            SlotsLabel.ReleaseIfNotNull();
        }

        // PORTED_RVA: 0x4e280ec
        public void SetNewState(bool isNew)
        {
            if (IsNewState != null)
            {
                IsNewState.State = isNew ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4e28188
        public void SetRank(int rank)
        {
            if (_rank != null)
            {
                _rank.State = rank;
            }
        }

        // PORTED_RVA: 0x4e28224
        public void SetElementalModifierActive(bool isActive)
        {
            if (ElementalModifierEnabledState != null)
            {
                ElementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4e282c0
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (ElementalModifierIcon != null)
            {
                ElementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x4e28358
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x4e2835c
        public InboxItemContainer()
        {
        }
    }
}
