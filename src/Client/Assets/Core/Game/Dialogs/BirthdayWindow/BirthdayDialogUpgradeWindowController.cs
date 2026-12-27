// PORTED_CLASS: Assets.Core.Game.Dialogs.BirthdayWindow.BirthdayDialogUpgradeWindowController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats;
using Assets.Core.Game.Dialogs.Wardrobe;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Resources;

namespace Assets.Core.Game.Dialogs.BirthdayWindow
{
    public sealed class BirthdayDialogUpgradeWindowController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly BirthdayDialogModelView _modelView;
        private readonly BirthdayDialogUpgradeWindowDescription _description;
        private readonly BirthdayDialogUpgradeSkinWindowContainer _container;
        private readonly IResource _currentGrade;
        private readonly IResource _resourceToUpgrade;
        private readonly PerkViewController _perkController;
        private readonly BirthdaySkinIcon _skinIcon;
        private int _curSelectedIndex;

        // PORTED_RVA: 0x529bc78
        public BirthdayDialogUpgradeWindowController(GameManager manager, BirthdayDialogModelView modelView, BirthdayDialogUpgradeWindowDescription description, BirthdayDialogUpgradeSkinWindowContainer container)
        {
            _manager = manager;
            _modelView = modelView;
            _description = description;
            _container = container;
            _currentGrade = _manager.Player.Resources[_description.CurrentUpgradeLevelResource];
            _resourceToUpgrade = _manager.Player.Resources[_description.ResourceToUpgrade];
            _perkController = new PerkViewController(_manager, _container.PerkViewContainer);
            _skinIcon = new BirthdaySkinIcon(_manager, _container.SkinIconContainer);
        }

        // PORTED_RVA: 0x52a554c
        protected override void OnActivate()
        {
            string spriteId = _manager.References.ResourceViewDescriptions[_resourceToUpgrade.Id].Icon;
            int index = GetProgressIndex();
            _container.CompletedGradeState.State = (int)Math.Round(_currentGrade.GetAmount());
            _container.ProgressResourceImage.sprite = _manager.LoadManager.GetSprite(spriteId);
            _container.SkinPreview.Init(_manager);
            _container.SkinPreview.Show();
            _perkController.Activate();
            DrawViewForIndex(index);
            Attach();
        }

        // PORTED_RVA: 0x52a5cd8
        private void DrawViewForIndex(int selectedIndex)
        {
            _skinIcon.Deactivate();
            _curSelectedIndex = selectedIndex;
            _container.SelectedGradeState.State = Math.Max(selectedIndex, 0);
            int currentGrade = (int)Math.Round(_currentGrade.GetAmount());
            int progressState;
            if (selectedIndex < currentGrade)
            {
                progressState = 1;
            }
            else
            {
                bool enabled = _description.ProgressEnableRequirementsPerUpgrade[selectedIndex].Check(_manager.Player, _manager.EntityContext.Arguments);
                progressState = enabled ? 0 : 2;
            }
            _container.EnableProgressState.State = progressState;
            _container.ProgressText.text = GetProgressText(selectedIndex);
            double required = _description.GetSkinButtonCostsPerUpgrade[selectedIndex].Generate(_manager.Player, _manager.EntityContext.Arguments);
            _container.ProgressImage.fillAmount = (float)(_resourceToUpgrade.GetAmount() / required);
            _container.GetSkinButton.interactable = _description.GetSkinButtonRequirementsPerUpgrade[selectedIndex].Check(_manager.Player, _manager.EntityContext.Arguments);
            _container.SkinPreview.Setup(_manager.Player.Character, _description.SkinsPerUpgrade[selectedIndex]);
            CharacterSkin skin = _manager.Player.Character.Skins.GetSkin(_description.SkinsPerUpgrade[selectedIndex]);
            _skinIcon.SetupSkin(skin);
            _skinIcon.Activate();
            DrawPerk(skin.ViewDescription.PerkId);
        }

        // PORTED_RVA: 0x52a68a0
        private string GetProgressText(int selectedIndex)
        {
            double required = _description.GetSkinButtonCostsPerUpgrade[selectedIndex].Generate(_manager.Player, _manager.EntityContext.Arguments);
            double current = Math.Min(Math.Round(_resourceToUpgrade.GetAmount()), required);
            return string.Format("{0} / {1}", current, required);
        }

        // PORTED_RVA: 0x52a6c48
        private void OnGetSkinButtonPressed()
        {
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
            }
            if (!_description.GetSkinButtonRequirementsPerUpgrade[_curSelectedIndex].Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                return;
            }
            PlayGettingSkinSound();
            _description.GetSkinButtonRewardsPerUpgrade[_curSelectedIndex].Award(_manager.Player, _manager.EntityContext.Arguments);
            DrawViewForIndex(GetProgressIndex());
        }

        // PORTED_RVA: 0x52a6fa4
        private void PlayGettingSkinSound()
        {
            if (_curSelectedIndex < 0 || _curSelectedIndex >= _description.SkinGettingSoundsPerUpgrade.Count)
            {
                return;
            }
            string sound = _description.SkinGettingSoundsPerUpgrade[_curSelectedIndex];
            if (_manager.SoundManager != null && !string.IsNullOrEmpty(sound))
            {
                _manager.SoundManager.PlaySound(sound);
            }
        }

        // PORTED_RVA: 0x52a7178
        private void OnCurrentGradeChanged(IResource resource, double oldvalue, double newvalue)
        {
            DrawViewForIndex(GetProgressIndex());
            _container.CompletedGradeState.State = (int)Math.Round(newvalue);
        }

        // PORTED_RVA: 0x52a7290
        private void OnResourceToUpgradeChanged(IResource resource, double oldvalue, double newvalue)
        {
            DrawViewForIndex(GetProgressIndex());
        }

        // PORTED_RVA: 0x52a5834
        private int GetProgressIndex()
        {
            int maxIndex = _description.SkinsPerUpgrade.Count - 1;
            int clampedGrade = Math.Min((int)Math.Round(_currentGrade.GetAmount()), maxIndex);
            if (clampedGrade == maxIndex)
            {
                return clampedGrade;
            }

            int index = 0;
            while (true)
            {
                double cost = _description.GetSkinButtonCostsPerUpgrade[index].Generate(_manager.Player, _manager.EntityContext.Arguments);
                if (_resourceToUpgrade.GetAmount() <= cost)
                {
                    return index;
                }
                if (index >= _description.SkinsPerUpgrade.Count - 1)
                {
                    return index;
                }
                index++;
            }
        }

        // PORTED_RVA: 0x52a6bb4
        private void DrawPerk(string perkId)
        {
            _manager.References.Perks.TryGetValue(perkId, out PerkDescription perk);
            _perkController.Draw(perk);
        }

        // PORTED_RVA: 0x52a72ac
        private void OnFirstGradeButtonClicked()
        {
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("sounds_interface_turn_tab_click");
            }
            DrawViewForIndex(0);
        }

        // PORTED_RVA: 0x52a7360
        private void OnSecondGradeButtonClicked()
        {
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("sounds_interface_turn_tab_click");
            }
            DrawViewForIndex(1);
        }

        // PORTED_RVA: 0x52a7414
        private void OnThirdGradeButtonClicked()
        {
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("sounds_interface_turn_tab_click");
            }
            DrawViewForIndex(2);
        }

        // PORTED_RVA: 0x52a74c8
        private void OnSkinDialogHidden()
        {
            _modelView.CallSkinDialogHidden();
        }

        // PORTED_RVA: 0x52a653c
        private void Attach()
        {
            _container.GetSkinButton.onClick.AddListener(OnGetSkinButtonPressed);
            _container.FirstGradeButton.onClick.AddListener(OnFirstGradeButtonClicked);
            _container.SecondGradeButton.onClick.AddListener(OnSecondGradeButtonClicked);
            _container.ThirdGradeButton.onClick.AddListener(OnThirdGradeButtonClicked);
            _currentGrade.AmountChanged += OnCurrentGradeChanged;
            _resourceToUpgrade.AmountChanged += OnResourceToUpgradeChanged;
            _container.SkinPreview.DialogHidden += OnSkinDialogHidden;
        }

        // PORTED_RVA: 0x52a74ec
        private void Detach()
        {
            _container.GetSkinButton.onClick.RemoveListener(OnGetSkinButtonPressed);
            _container.FirstGradeButton.onClick.RemoveListener(OnFirstGradeButtonClicked);
            _container.SecondGradeButton.onClick.RemoveListener(OnSecondGradeButtonClicked);
            _container.ThirdGradeButton.onClick.RemoveListener(OnThirdGradeButtonClicked);
            _currentGrade.AmountChanged -= OnCurrentGradeChanged;
            _resourceToUpgrade.AmountChanged -= OnResourceToUpgradeChanged;
            _container.SkinPreview.DialogHidden -= OnSkinDialogHidden;
        }

        // PORTED_RVA: 0x52a7858
        protected override void OnDeactivate()
        {
            Detach();
            _skinIcon.Deactivate();
            _container.SkinPreview.Hide();
            _container.SkinPreview.Dispose();
            _perkController.Deactivate();
        }
    }
}
