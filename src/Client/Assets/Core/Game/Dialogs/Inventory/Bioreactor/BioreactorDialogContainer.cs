// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Bioreactor.BioreactorDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.Dialogs.Inventory.Bioreactor.View;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using Assets.Core.Game.UI;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Bioreactor
{
    public sealed class BioreactorDialogContainer : MonoBehaviour
    {
        [Space]
        [Header("Base Setup")]
        public GameObject Root;
        public AnimatedStackDropController StackDropController;
        public GameObject ProcessPanelRoot;
        public GameObject BioreactorItemsPanelRoot;
        public float AmbientSound = 0.5f;
        [Space]
        [Header("Header Setup")]
        public CustomText HeaderName;
        public CustomText HeaderLevel;
        public CustomText DescriptionText;
        [Space]
        [Header("Bioreactor Items")]
        public List<BioreactorItemContainer> BioreactorItemContainers;
        public float FillItemTextAnimationTime = 4f;
        [Space]
        [Header("Animations Settings")]
        public RotateAnimation RotateAnimation;
        public List<StateGameObject> AnimatedLines;
        public List<StateGameObject> PlugLines;
        public Animation LineAnimation;
        public LabelNotifyController AddedEnergyNotify;
        public float LineAnimationTime = 2f;
        [Space]
        [Header("Buttons Setup")]
        public Button CloseUpgradeButton;
        public Button OpenUpgradeButton;
        public ButtonControl ListButton;
        [Space]
        [Header("Upgrade Panel Settings")]
        public CustomText UpgradePanelDescriptionText;
        public float UpgradeAnimationTime = 4f;
        public BioreactorCollectionContainer UpgradeCollectionContainer;
        [Space]
        [Header("Info Panel Setup")]
        public GameObject InfoListPanelRoot;
        public CustomText InfoPanelDescription;
        public List<BioreactorInfoItemContainer> HelpInfoItems;
        private BioreactorViewDescription _view;
        private float _animationStopTime;
        private float _upgradeTextShowStopTime;
        private float _itemFillTextShowStopTime;
        private bool _isWindowAnimated;
        private bool _isUpgradeTextShown;
        private bool _isItemFillTextShown;

        // PORTED_RVA: 0x515ce48
        public void UpdateItemsPanelView(ISoundManager soundManager, IExperienceResource energy, int maxLevel, int addedAmountToShow, bool isAnimated)
        {
            int availableLevelIndex = energy.AvailableLevelIndex;
            bool notFull = CheckItemNotFull(energy, availableLevelIndex);
            SetupAnimatedLines(maxLevel, availableLevelIndex - (notFull ? 0 : 1));
            for (int i = 0; i <= maxLevel; i++)
            {
                int prevExp = i == 0 ? 0 : energy.GetExperienceAmount(i - 1);
                double curAmount = energy.GetAmount();
                int curExp = energy.GetExperienceAmount(i);
                float fill = i < availableLevelIndex ? 1f : (float)((curAmount - prevExp) / (curExp - prevExp));
                FillBioreactorItem(i, fill, soundManager, isAnimated);
            }
            if (addedAmountToShow > 0)
            {
                AnimateAddEnergy(addedAmountToShow);
            }
            else
            {
                HideAnimationsComponent(maxLevel);
            }
        }

        // PORTED_RVA: 0x515dd68
        private void HideAnimationsComponent(int reactorLvl)
        {
            for (int i = 0; i <= reactorLvl && i < PlugLines.Count && i < AnimatedLines.Count; i++)
            {
                PlugLines[i].State = 0;
                AnimatedLines[i].State = 1;
            }
            AddedEnergyNotify.gameObject.SetSafeActive(false);
        }

        // PORTED_RVA: 0x515a484
        public void ShowUpgradeText(int curLvl, BioreactorViewDescription view)
        {
            _isUpgradeTextShown = true;
            _upgradeTextShowStopTime = Time.time + UpgradeAnimationTime;
            UpgradePanelDescriptionText.text = LocalizationManager.GetTermTranslation(view.UpgradeDescriptions[curLvl].DescriptionPanelTerm);
        }

        // PORTED_RVA: 0x5159818
        public void HideUpgradeText()
        {
            _isUpgradeTextShown = false;
            UpgradePanelDescriptionText.text = string.Empty;
        }

        // PORTED_RVA: 0x515bd78
        public void StopAnimation()
        {
            _isWindowAnimated = false;
            LineAnimation.PlayFromStart();
            LineAnimation.Stop();
            RotateAnimation.StopAndReset();
            AddedEnergyNotify.Dispose();
        }

        // PORTED_RVA: 0x515954c
        public void FillWindowText(BioreactorViewDescription view, int bioreactorLevel)
        {
            _view = view;
            HeaderLevel.text = string.Format("{0} {1}", bioreactorLevel + 1, LocalizationManager.GetTermTranslation(view.HeaderLevelTerm));
            HeaderName.text = LocalizationManager.GetTermTranslation(view.HeaderNameTerm);
            DescriptionText.text = LocalizationManager.GetTermTranslation(view.HeaderDescriptionTerm);
            for (int i = 1; i < BioreactorItemContainers.Count; i++)
            {
                BioreactorItemContainers[i].LockLevelText.text = LocalizationManager.GetTermTranslation(view.UpgradeDescriptions[i].BioreactorItemLockTerm);
            }
        }

        // PORTED_RVA: 0x515d7e0
        private static bool CheckItemNotFull(IExperienceResource energy, int curAvailableLevel)
        {
            double curAmount = energy.GetAmount();
            int prevExp = energy.GetExperienceAmount(curAvailableLevel == 0 ? 0 : curAvailableLevel - 1);
            return Math.Abs(curAmount - prevExp) > 0.001;
        }

        // PORTED_RVA: 0x515d948
        private void SetupAnimatedLines(int maxLvl, int desiredAnimation)
        {
            desiredAnimation = Math.Max(0, desiredAnimation);
            for (int i = 0; i <= maxLvl && i < PlugLines.Count && i < AnimatedLines.Count; i++)
            {
                PlugLines[i].State = desiredAnimation == i ? 1 : 0;
                AnimatedLines[i].State = desiredAnimation != i ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x515dc98
        private void AnimateAddEnergy(int addedAmountToShow)
        {
            AddedEnergyNotify.gameObject.SetSafeActive(true);
            if (_isWindowAnimated)
            {
                AddedEnergyNotify.Dispose();
                RotateAnimation.Stop();
            }
            AddedEnergyNotify.Show(addedAmountToShow.ToString());
            LineAnimation.PlayFromStart();
            RotateAnimation.Play();
            _isWindowAnimated = true;
            _animationStopTime = Time.time + LineAnimationTime;
        }

        // PORTED_RVA: 0x515da3c
        private void FillBioreactorItem(int itemIndex, float percentageOfFill, ISoundManager soundManager, bool isAnimated)
        {
            BioreactorItemContainer item = BioreactorItemContainers[itemIndex];
            item.FillBioreactorItem(percentageOfFill, _view, soundManager, isAnimated);
            if (isAnimated && item.IsFillState.State == 0 && Mathf.Approximately(percentageOfFill, 1f))
            {
                _isItemFillTextShown = true;
                _itemFillTextShowStopTime = Time.time + FillItemTextAnimationTime;
                UpgradePanelDescriptionText.text = LocalizationManager.GetTermTranslation(_view.UpgradeDescriptions[itemIndex].BioreactorItemFullTerm) ?? string.Empty;
            }
        }

        // PORTED_RVA: 0x515dfd8
        private void HideFillItemText()
        {
            _isItemFillTextShown = false;
            if (!_isUpgradeTextShown)
            {
                UpgradePanelDescriptionText.text = string.Empty;
            }
        }

        // PORTED_RVA: 0x515e014
        private void Update()
        {
            if (_isWindowAnimated && Time.time > _animationStopTime)
            {
                StopAnimation();
            }
            if (_isUpgradeTextShown && Time.time > _upgradeTextShowStopTime)
            {
                HideUpgradeText();
            }
            if (_isItemFillTextShown && Time.time > _itemFillTextShowStopTime)
            {
                HideFillItemText();
            }
        }

        // PORTED_RVA: 0x515e094
        public BioreactorDialogContainer()
        {
        }
    }
}
