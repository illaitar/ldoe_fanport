// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ConfirmCrossbreedCatsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Cats.NewKitten;
using Assets.Core.Game.Dialogs.Cats.Playpen;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Cats;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class ConfirmCrossbreedCatsDialog : YesNoDialog
    {
        [SerializeField]
        private CustomText _experienceText;

        [SerializeField]
        private CustomText _name;

        [SerializeField]
        private CustomText _headerHint;

        [SerializeField]
        private CustomText _bottomHint;

        [SerializeField]
        private CustomText _bottomLevelUpHint;

        [SerializeField]
        private Image _image;

        [SerializeField]
        private Image _colorImage;

        [SerializeField]
        private StateRectTransform _kittenCollarState;

        [SerializeField]
        private StateElementBase _rankState;

        [SerializeField]
        private StateElementBase _appearanceSelectedState;

        [SerializeField]
        private StateElementBase _levelUpIconState;

        [SerializeField]
        private StateElementBase _levelUpHintState;

        [SerializeField]
        private List<CatRewardItemContainer> _rewardsList;

        private CatData _catData;
        private CatRewardsController _rewardsController;
        private readonly List<string> _ranksLiters = new List<string>
        {
            string.Empty,
            "I",
            "II",
            "III",
            "IV",
            "V"
        };

        // PORTED_RVA: 0x4f0d2d8
        public void Setup(CatData catData, bool isAppearanceSelected, bool isKittenLevelUp, string contentId)
        {
            base.Setup(contentId);
            UpdateCatData(catData, isAppearanceSelected, isKittenLevelUp);
        }

        // PORTED_RVA: 0x4f0d440
        public void Setup(CatData catData, bool isAppearanceSelected, bool isKittenLevelUp, string caption, string description, string confirm, bool enableCancelButton = true)
        {
            base.Setup(caption, description, confirm, enableCancelButton);
            UpdateCatData(catData, isAppearanceSelected, isKittenLevelUp);
        }

        // PORTED_RVA: 0x4f0d320
        private void UpdateCatData(CatData catData, bool isAppearanceSelected, bool isKittenLevelUp)
        {
            _catData = catData;
            IDictionary<string, object> dialogParams = _manager.References.OverlayDialogs[Id].Params;
            CatsModel catsModel = _manager.Player.CatsModel;
            int kittenRank = catsModel.CalculateRank(catData.Experience);
            UpdateStates(isAppearanceSelected, isKittenLevelUp, kittenRank);
            UpdateIcon(isAppearanceSelected, catData);
            UpdateCatText(catData, dialogParams, catsModel);
            UpdateHints(catData, isAppearanceSelected, isKittenLevelUp, kittenRank, dialogParams);
        }

        // PORTED_RVA: 0x4f0d5ac
        private void UpdateCatText(CatData catData, IDictionary<string, object> dialogParams, CatsModel catsModel)
        {
            string experienceTerm = LocalizationManager.GetTermTranslation(dialogParams.GetString("experience_term", string.Empty), true);
            _experienceText.text = string.Format(experienceTerm, catData.Experience);
            _name.text = LocalizationManager.GetTermTranslation(dialogParams.GetString("kitten_name_placeholder", string.Empty), true);
        }

        // PORTED_RVA: 0x4f0d494
        private void UpdateStates(bool isAppearanceSelected, bool isKittenLevelUp, int kittenRank)
        {
            _appearanceSelectedState.State = isAppearanceSelected ? 0 : 1;
            _levelUpIconState.State = isKittenLevelUp ? 0 : 2;
            _levelUpHintState.State = isKittenLevelUp ? 1 : 0;
            _rankState.State = kittenRank;
        }

        // PORTED_RVA: 0x4f0d520
        private void UpdateIcon(bool isAppearanceSelected, CatData catData)
        {
            if (!isAppearanceSelected)
            {
                return;
            }

            CatIconInfo iconInfo = _manager.Player.CatsModel.GetIcon(_manager, catData);
            _image.sprite = iconInfo.Icon;
            _colorImage.sprite = iconInfo.ColorIcon;
        }

        // PORTED_RVA: 0x4f0d73c
        private void UpdateHints(CatData catData, bool isAppearanceSelected, bool isKittenLevelUp, int kittenRank, IDictionary<string, object> dialogParams)
        {
            int totalRewards = kittenRank - (isKittenLevelUp ? 1 : 0);
            int emptyRewards = 0;
            for (int i = 0; i < totalRewards && i < catData.Rewards.Count; i++)
            {
                if (string.IsNullOrEmpty(catData.Rewards[i]))
                {
                    emptyRewards++;
                }
            }

            string appearanceKey = isAppearanceSelected ? "appearance_selected_term" : "appearance_not_selected_term";
            string appearanceTerm = dialogParams.GetString(appearanceKey, string.Empty);
            string rewardsFraction = string.Format("{0}/{1}", totalRewards - emptyRewards, totalRewards);
            string headerHintFormat = LocalizationManager.GetTermTranslation(dialogParams.GetString("crossbreeding_header_hint", string.Empty), true);
            _headerHint.text = string.Format(headerHintFormat, LocalizationManager.GetTermTranslation(appearanceTerm, true), rewardsFraction);

            string togglesKey = isAppearanceSelected && emptyRewards <= 0 ? "toggles_selected_term" : "toggles_not_selected_term";
            _bottomHint.text = LocalizationManager.GetTermTranslation(dialogParams.GetString(togglesKey, string.Empty), true);

            string bottomLevelUpFormat = LocalizationManager.GetTermTranslation(dialogParams.GetString("bottom_level_up_hint", string.Empty), true);
            _bottomLevelUpHint.text = string.Format(bottomLevelUpFormat, _ranksLiters[kittenRank]);
        }

        // PORTED_RVA: 0x4f0db0c
        protected override void OnShow()
        {
            base.OnShow();
            IDictionary<string, object> dialogParams = _manager.References.OverlayDialogs[Id].Params;
            _rewardsController = new CatRewardsController(
                _manager,
                _rewardsList,
                _catData,
                (dialogParams.GetString("random_reward_tooltip_header", string.Empty),
                 dialogParams.GetString("random_reward_tooltip_body", string.Empty)));
            _rewardsController.Activate();
            CatsHelper.InitCatRewards(_manager, _catData, _rewardsList, true);
        }

        // PORTED_RVA: 0x4f0dcbc
        protected override void OnHide()
        {
            base.OnHide();
            _rewardsController?.Deactivate();
        }

        // PORTED_RVA: 0x4f0dce8
        protected override void OnDispose()
        {
            base.OnDispose();
            _rewardsController?.Deactivate();
        }

        // PORTED_RVA: 0x4f0dd14
        public ConfirmCrossbreedCatsDialog()
        {
        }
    }
}
