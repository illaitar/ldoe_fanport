// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadCellBinder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.TrophyRoad;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadCellBinder : IElementalAttackModifierContainer, ILongPressHandler, IDisposable
    {
        private const int MaxPetRank = 4;

        private readonly GameManager _manager;
        private readonly TrophyRoadCellContainer _view;
        private readonly Func<string, Sprite> _getSprite;
        private SingleRewardInfo _info;
        private bool _isDisplayed;
        private bool _isClaimAvailable;

        // PORTED_RVA: 0x4d6ee00
        public TrophyRoadCellContainer Root => _view;

        // PORTED_RVA: 0x4d6ed74
        public TrophyRoadCellBinder(GameManager manager, TrophyRoadCellContainer view, Func<string, Sprite> getSprite)
        {
            _isDisplayed = true;
            _manager = manager;
            _view = view;
            _getSprite = getSprite;
            _view.LongPress.Handler = this;
        }

        // PORTED_RVA: 0x4d6ee08
        public void Dispose()
        {
            _view.SetGlowAnimated(false);
            _view.LongPress.Cancel();
            _view.LongPress.Handler = null;
        }

        // PORTED_RVA: 0x4d6f0cc
        public void Bind(SingleRewardInfo info)
        {
            if (info == null)
            {
                return;
            }

            _info = info;
            SetIcon(info.SpriteId);
            SetAmount(info);
            ApplyType(info);
            ApplyState(GetState(info), info.RewardType == RewardType.Premium);
            ApplyPetRank(info);
            ApplyCatRank(info);
            ApplyWeaponSlots(info);
            ApplyElementalModifier(info);
        }

        // PORTED_RVA: 0x4d6fc48
        public void SetElementalModifierActive(bool isActive)
        {
            VisualElement part = isActive ? _view.EnsureArmorIcon() : _view.ArmorIcon;
            if (part != null)
            {
                SetPartShown(part, isActive);
            }
        }

        // PORTED_RVA: 0x4d6fd44
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (spriteItem == null)
            {
                return;
            }

            _view.EnsureArmorIcon().style.backgroundImage = new StyleBackground(Background.FromSprite(spriteItem));
        }

        // PORTED_RVA: 0x4d6fea4
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x4d6fea8
        public void SetDisplayed(bool isDisplayed)
        {
            _isDisplayed = isDisplayed;
            _view.EnableInClassList("tr-hidden", !isDisplayed);
            RefreshGlowAnimation();
        }

        // PORTED_RVA: 0x4d6ff4c
        public void OnLongPressStarted()
        {
            if (_info != null)
            {
                _manager.ModelView.TooltipModelView.ShowStackOrPlainTooltip(_info, Vector3.zero, Vector3.zero);
            }
        }

        // PORTED_RVA: 0x4d6ffe0
        public void OnLongPressEnded()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4d6f4cc
        private TrophyRoadRewardCellState GetState(SingleRewardInfo info)
        {
            if (info.Claimed)
            {
                return TrophyRoadRewardCellState.Claimed;
            }

            if (info.RewardLockType != RewardLockType.Unlock)
            {
                return TrophyRoadRewardCellState.Locked;
            }

            return info.ClaimAvailable ? TrophyRoadRewardCellState.ClaimAvailable : TrophyRoadRewardCellState.Unclaimed;
        }

        // PORTED_RVA: 0x4d6f504
        private void ApplyState(TrophyRoadRewardCellState state, bool isPremium)
        {
            _isClaimAvailable = state == TrophyRoadRewardCellState.ClaimAvailable;
            if (state == TrophyRoadRewardCellState.Locked && isPremium)
            {
                _view.EnsureLock();
            }
            else if (state == TrophyRoadRewardCellState.Claimed)
            {
                _view.EnsureClaimedMark();
            }

            _view.EnableInClassList("tr-cell--locked", state == TrophyRoadRewardCellState.Locked);
            _view.EnableInClassList("tr-cell--claimed", state == TrophyRoadRewardCellState.Claimed);
            _view.EnableInClassList("tr-cell--claim-available", _isClaimAvailable);
            RefreshGlowAnimation();
        }

        // PORTED_RVA: 0x4d6ff18
        private void RefreshGlowAnimation()
        {
            _view.SetGlowAnimated(_isDisplayed && _isClaimAvailable);
        }

        // PORTED_RVA: 0x4d6f3d0
        private void ApplyType(SingleRewardInfo info)
        {
            RewardType rewardType = info.RewardType;
            bool isBlueprint;
            if (rewardType == RewardType.BluePrintBundle)
            {
                _view.EnsureBlueprintStack();
                isBlueprint = true;
            }
            else if (rewardType == RewardType.BluePrint)
            {
                _view.EnsureBlueprint();
                isBlueprint = true;
            }
            else
            {
                isBlueprint = false;
            }

            _view.EnableInClassList("tr-cell--premium", rewardType == RewardType.Premium);
            _view.EnableInClassList("tr-cell--blueprint", isBlueprint);
            _view.EnableInClassList("tr-cell--bundle", rewardType == RewardType.BluePrintBundle);
        }

        // PORTED_RVA: 0x4d6f610
        private void ApplyPetRank(SingleRewardInfo info)
        {
            int rank = info.Rank;
            int clamped = rank < MaxPetRank ? rank : MaxPetRank;
            if (rank <= 0)
            {
                VisualElement rankElement = _view.Rank;
                if (rankElement != null)
                {
                    SetPartShown(rankElement, false);
                }

                return;
            }

            SetPartShown(_view.EnsureRank(), true);
            SetPartShown(_view.RankBadge, rank > 3);
            IReadOnlyList<VisualElement> pips = _view.RankPips;
            for (int i = 0; i < pips.Count; i++)
            {
                bool isShown = rank > 3 ? i == 0 : i < Math.Max(0, clamped);
                SetPartShown(pips[i], isShown);
            }
        }

        // PORTED_RVA: 0x4d6f7fc
        private void ApplyCatRank(SingleRewardInfo info)
        {
            if (string.IsNullOrEmpty(info.CatRank))
            {
                Label catRank = _view.CatRank;
                if (catRank != null)
                {
                    SetPartShown(catRank, false);
                }

                return;
            }

            Label ensured = _view.EnsureCatRank();
            SetPartShown(ensured, true);
            UiToolkitViewUtils.SetText(ensured, info.CatRank);
        }

        // PORTED_RVA: 0x4d6f884
        private void ApplyWeaponSlots(SingleRewardInfo info)
        {
            List<Color> weaponSlotsColors = !string.IsNullOrEmpty(info.WeaponSlotsDots)
                ? info.GetWeaponSlotsColors(_manager)
                : null;
            if (weaponSlotsColors == null || weaponSlotsColors.Count == 0)
            {
                VisualElement modifications = _view.Modifications;
                if (modifications != null)
                {
                    SetPartShown(modifications, false);
                }

                return;
            }

            VisualElement ensured = _view.EnsureModifications();
            SetPartShown(ensured, true);
            int childCount = ensured.childCount;
            while (childCount < weaponSlotsColors.Count)
            {
                VisualElement pip = new VisualElement();
                pip.pickingMode = PickingMode.Ignore;
                pip.AddToClassList("tr-cell__modification-pip");
                ensured.Add(pip);
                childCount++;
            }

            for (int i = 0; i < ensured.childCount; i++)
            {
                VisualElement child = ensured[i];
                bool inRange = i < weaponSlotsColors.Count;
                child.EnableInClassList("tr-hidden", !inRange);
                if (inRange)
                {
                    child.style.backgroundColor = new StyleColor(weaponSlotsColors[i]);
                }
            }
        }

        // PORTED_RVA: 0x4d6fb70
        private void ApplyElementalModifier(SingleRewardInfo info)
        {
            info.GetElementalAttackViewDescription(_manager.References).Draw(this, _getSprite);
        }

        // PORTED_RVA: 0x4d6f310
        private void SetAmount(SingleRewardInfo info)
        {
            bool showAmount = info.ShowAmount && info.Amount > 1.0;
            _view.EnableInClassList("tr-cell--no-amount", !showAmount);
            if (showAmount)
            {
                _view.Amount.text = info.GetFormattedAmount();
            }
        }

        // PORTED_RVA: 0x4d6f184
        private void SetIcon(string spriteId)
        {
            if (string.IsNullOrEmpty(spriteId))
            {
                return;
            }

            Sprite sprite = _manager.LoadManager.GetSprite(spriteId);
            if (sprite != null)
            {
                _view.Icon.style.backgroundImage = new StyleBackground(Background.FromSprite(sprite));
            }
        }

        // PORTED_RVA: 0x4d6fcbc
        private void SetPartShown(VisualElement part, bool isShown)
        {
            part.EnableInClassList("tr-cell__part--shown", isShown);
        }
    }
}
