// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionLevelUpController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Companions;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Shop.ShopRedirect;
using Common.ReactCore;
using Common.ReactCoreExtensions.Controllers;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionLevelUpController : IController
    {
        private const string ClickSound = "sounds_interface_main_click";
        private const string LevelUpTerm = "ui_mercenary_dialog_levelup_btn";
        private const string RankUpTerm = "ui_mercenary_dialog_rankup_btn";
        private const string LevelUpHintTerm = "ui_mercenary_dialog_grade_hint";
        private const string RankUpHintTerm = "ui_mercenary_dialog_rankup_hint";
        private const string RevealRankClass = "merc-dialog--reveal-rank";
        private const long ResultShowMs = 2500L;
        private const long RevealStartMs = 30L;
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly CompanionDialogContainer _view;
        private readonly ControllersCollection _controllers = new ControllersCollection();
        private readonly List<CompanionResourceSlotController> _slots = new List<CompanionResourceSlotController>();
        private readonly List<CompanionPriceItem> _priceItems = new List<CompanionPriceItem>();
        private IVisualElementScheduledItem _resultTimer;
        private IVisualElementScheduledItem _revealTimer;

        // PORTED_RVA: 0x53050a4
        public CompanionLevelUpController(GameManager manager, CompanionDialogModel model, CompanionDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x53066e8
        public void Activate()
        {
            _view.LevelUpButton.clicked += OnLevelUpClicked;
            _model.Changed.OnCall += Draw;
            _model.UpgradeChanged.OnCall += Draw;
            Draw();
        }

        // PORTED_RVA: 0x5306b88
        public void Deactivate()
        {
            _view.LevelUpButton.clicked -= OnLevelUpClicked;
            _model.Changed.OnCall -= Draw;
            _model.UpgradeChanged.OnCall -= Draw;
            _view.UpgradeFx.StopAndReset();
            StopResultTimer();
            StopReveal();
            ClearSlots();
        }

        // PORTED_RVA: 0x5306f2c
        private void OnLevelUpClicked()
        {
            _manager.SoundManager.PlaySound(ClickSound);
            if (!_model.IsUpgrading)
            {
                _model.StartUpgrade();
                return;
            }

            CompanionService companions = _model.Companions;
            string companionId = _model.CompanionId;
            if (!companions.CanUpgrade(companionId))
            {
                OpenShop();
                return;
            }

            CompanionUpgrade upgrade = companions.GetUpgrade(companionId);
            if (upgrade == CompanionUpgrade.Rank)
            {
                if (!companions.CanRankUp(companionId))
                {
                    return;
                }

                companions.GetRank(companionId);
                if (!companions.RankUp(companionId))
                {
                    return;
                }

                string sound = _model.TryGetCompanion(out _, out CompanionViewDescription view)
                    ? view.RankUpSound
                    : CompanionViewDescription.DefaultRankUpSound;
                PlayUpgradeFx(sound);
            }
            else
            {
                if (upgrade != CompanionUpgrade.Level || !companions.LevelUp(companionId))
                {
                    return;
                }

                string sound = _model.TryGetCompanion(out _, out CompanionViewDescription view)
                    ? view.LevelUpSound
                    : CompanionViewDescription.DefaultLevelUpSound;
                PlayUpgradeFx(sound);
                if (companions.GetUpgrade(companionId) == CompanionUpgrade.Max)
                {
                    ShowResult(CompanionUpgradeResult.MaxLevel, 0);
                }
            }

            PlayReveal();
        }

        // PORTED_RVA: 0x5307140
        private void OpenShop()
        {
            ShopRedirectDescription redirect = _model.TryGetCompanion(out _, out CompanionViewDescription view)
                ? view.UpgradeShopRedirect
                : ShopRedirectDescription.Empty;
            _model.Hide();
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", redirect.GetShopDialogParams());
        }

        // PORTED_RVA: 0x5307244
        private void PlayUpgradeFx(string sound)
        {
            _manager.SoundManager.PlaySound(sound);
            if (!_view.UpgradeFx.IsPlaying)
            {
                _view.UpgradeFx.Play();
            }

            _model.UpgradePerformed.Call();
        }

        // PORTED_RVA: 0x53074ac
        private void PlayReveal()
        {
            StopReveal();
            _view.AddToClassList("merc-dialog--reveal");
            _revealTimer = _view.schedule.Execute(() => _view.RemoveFromClassList("merc-dialog--reveal")).StartingIn(RevealStartMs);
        }

        // PORTED_RVA: 0x5306d94
        private void StopReveal()
        {
            _revealTimer?.Pause();
            _revealTimer = null;
            _view.RemoveFromClassList("merc-dialog--reveal");
            _view.RemoveFromClassList(RevealRankClass);
        }

        // PORTED_RVA: 0x53072bc
        private void ShowResult(CompanionUpgradeResult result, int fromRank)
        {
            StopResultTimer();
            _model.ShowUpgradeResult(result, fromRank);
            if (_model.Companions.GetUpgrade(_model.CompanionId) == CompanionUpgrade.Max)
            {
                return;
            }

            _resultTimer = _view.schedule.Execute(OnResultShown).StartingIn(ResultShowMs);
        }

        // PORTED_RVA: 0x5307668
        private void OnResultShown()
        {
            _resultTimer = null;
            if (!_model.IsUpgrading || _model.UpgradeResult == CompanionUpgradeResult.None)
            {
                return;
            }

            _model.ClearUpgradeResult();
            PlayReveal();
        }

        // PORTED_RVA: 0x5306ce4
        private void StopResultTimer()
        {
            _resultTimer?.Pause();
            _resultTimer = null;
        }

        // PORTED_RVA: 0x530681c
        private void Draw()
        {
            if (!_model.IsUpgrading)
            {
                StopResultTimer();
            }

            CompanionService companions = _model.Companions;
            string companionId = _model.CompanionId;
            CompanionUpgrade upgrade = companions.GetUpgrade(companionId);
            IPrice price = companions.GetUpgradePrice(companionId);
            bool hidePrice = _model.IsUpgrading && _model.UpgradeResult > CompanionUpgradeResult.LevelUp;
            bool showPrice = price != null && !hidePrice;

            UiToolkitViewUtils.SetDisplayed(_view.ResourcesDivider, showPrice);
            UiToolkitViewUtils.SetDisplayed(_view.Resources, showPrice);
            UiToolkitViewUtils.SetDisplayed(_view.LevelUpHolder, showPrice);
            UiToolkitViewUtils.SetDisplayed(_view.StatusPlate, !_model.IsUpgrading && upgrade == CompanionUpgrade.Max && companions.IsUnlocked(companionId));

            bool isRankHint = upgrade == CompanionUpgrade.Rank;
            if (_model.UpgradeResult == CompanionUpgradeResult.MaxLevel)
            {
                isRankHint = false;
            }
            else if (_model.UpgradeResult == CompanionUpgradeResult.RankUp)
            {
                isRankHint = true;
            }

            _view.LevelUpButtonText.Term = upgrade == CompanionUpgrade.Rank ? RankUpTerm : LevelUpTerm;
            _view.LevelUpHint.Term = isRankHint ? RankUpHintTerm : LevelUpHintTerm;
            _view.LevelUpButton.SetEnabled(showPrice);

            _priceItems.Clear();
            if (showPrice)
            {
                CompanionPriceItem.Collect(_manager, price, _priceItems);
            }

            if (_slots.Count != _priceItems.Count)
            {
                CreateSlots();
            }

            for (int i = 0; i < _slots.Count; i++)
            {
                _slots[i].Draw(_priceItems[i]);
            }
        }

        // PORTED_RVA: 0x53082f8
        private void CreateSlots()
        {
            ClearSlots();
            if (_view.ResourceSlotTemplate == null)
            {
                return;
            }

            for (int i = 0; i < _priceItems.Count; i++)
            {
                CompanionResourceSlotContainer slot = UiToolkitViewUtils.Clone<CompanionResourceSlotContainer>(_view.ResourceSlotTemplate, _view.Resources);
                slot.Build();
                _slots.Add(new CompanionResourceSlotController(_manager, slot));
            }

            _controllers.Create(_slots);
            _controllers.Activate();
        }

        // PORTED_RVA: 0x5306e9c
        private void ClearSlots()
        {
            _controllers.Deactivate();
            _controllers.Clear();
            _slots.Clear();
        }
    }
}
