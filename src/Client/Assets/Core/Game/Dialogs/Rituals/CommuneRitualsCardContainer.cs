// PORTED_CLASS: Assets.Core.Game.Dialogs.Rituals.CommuneRitualsCardContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Rituals
{
    public class CommuneRitualsCardContainer : MonoBehaviour
    {
        [SerializeField]
        private StateElementBase _state;
        [SerializeField]
        private Image _backgroundIcon;
        [SerializeField]
        private Image _icon;
        [SerializeField]
        private CustomText _nameText;
        [SerializeField]
        private CustomText _descriptionText;
        [SerializeField]
        private Button _button;
        [SerializeField]
        private RewardCell[] _weaponCells;
        [Space]
        [SerializeField]
        private StateElementBase _difficultyState;
        [SerializeField]
        private CustomText _difficultyText;
        [Space]
        [SerializeField]
        private CustomText _lockedDescriptionText;
        [Space]
        [SerializeField]
        private StateElementBase _rewardsState;
        [SerializeField]
        private Image _firstResourceRewardIcon;
        [SerializeField]
        private CustomText _firstResourceRewardAmount;
        [SerializeField]
        private Image _secondResourceRewardIcon;
        [SerializeField]
        private CustomText _secondResourceRewardAmount;
        [Space]
        [SerializeField]
        private UIElementObject _uiElementObject;

        // PORTED_RVA: 0x4e9e518
        public Button Button => _button;

        // PORTED_RVA: 0x4e9e520
        public RewardCell[] WeaponCells => _weaponCells;

        // PORTED_RVA: 0x4e9e528
        public void SetId(string id)
        {
            _uiElementObject.ChangeUIId(id);
        }

        // PORTED_RVA: 0x4e9e540
        public void SetAvailableState(bool isAvailable)
        {
            _state.State = isAvailable ? 1 : 0;
        }

        // PORTED_RVA: 0x4e9e560
        public void SetImage(Sprite backgroundSprite, Sprite sprite)
        {
            _backgroundIcon.sprite = backgroundSprite;
            _icon.sprite = sprite;
        }

        // PORTED_RVA: 0x4e9e5a0
        public void SetSelectedState(bool isSelected, bool isFree)
        {
            _state.State = isSelected ? (isFree ? 2 : 3) : 1;
        }

        // PORTED_RVA: 0x4e9e5d0
        public void SetDifficultyState(int state)
        {
            _difficultyState.State = state;
        }

        // PORTED_RVA: 0x4e9e5ec
        public void SetDifficultyText(string text)
        {
            _difficultyText.text = text;
        }

        // PORTED_RVA: 0x4e9e604
        public void SetNameText(string name)
        {
            _nameText.text = name;
        }

        // PORTED_RVA: 0x4e9e61c
        public void SetDescriptionText(string description)
        {
            _descriptionText.text = description;
        }

        // PORTED_RVA: 0x4e9e634
        public void SetLockedDescriptionText(string lockedDescription)
        {
            _lockedDescriptionText.text = lockedDescription;
        }

        // PORTED_RVA: 0x4e9e64c
        public void SetRewards((Sprite, string) firstReward)
        {
            _rewardsState.State = 0;
            _firstResourceRewardIcon.sprite = firstReward.Item1;
            _firstResourceRewardAmount.text = firstReward.Item2;
        }

        // PORTED_RVA: 0x4e9e6ac
        public void SetRewards((Sprite, string) firstReward, (Sprite, string) secondReward)
        {
            _rewardsState.State = 1;
            _firstResourceRewardIcon.sprite = firstReward.Item1;
            _firstResourceRewardAmount.text = firstReward.Item2;
            _secondResourceRewardIcon.sprite = secondReward.Item1;
            _secondResourceRewardAmount.text = secondReward.Item2;
        }

        // PORTED_RVA: 0x4e9e744
        public CommuneRitualsCardContainer()
        {
        }
    }
}
