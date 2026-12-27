// PORTED_CLASS: Assets.Core.Game.Dialogs.Rituals.CommuneRitualsCardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.Users;
using I2.Loc;
using LdoeClient.Utils;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Rituals
{
    public class CommuneRitualsCardController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly Player _player;
        private readonly CommuneRitualsCardDescription _description;
        private readonly CommuneRitualsCardContainer _container;
        private readonly Selection<CommuneRitualsCardController> _selection;
        private readonly ISyncPrice _startPrice;
        private readonly int _difficulty;
        private CommuneRitualDescription _currentRitualDescription;
        private (Sprite, string) _firstReward;
        private (Sprite, string) _secondReward;

        // PORTED_RVA: 0x4e9e74c
        public CommuneRitualsCardController(
            GameManager manager,
            CommuneRitualsCardDescription description,
            CommuneRitualsCardContainer container,
            Selection<CommuneRitualsCardController> selection,
            ISyncPrice startPrice,
            int difficulty)
        {
            _manager = manager;
            _player = _manager.Player;
            _description = description;
            _container = container;
            _selection = selection;
            _startPrice = startPrice;
            _difficulty = difficulty;
        }

        // PORTED_RVA: 0x4e9e80c
        protected override void OnActivate()
        {
            _container.SetId(_description.Id);
            _container.SetDifficultyState(_difficulty);
            _container.SetDifficultyText(LocalizationManager.GetTermTranslation(_description.DifficultyTerm, true));
            Attach();
        }

        // PORTED_RVA: 0x4e9ea10
        public void StartRitual()
        {
            if (_currentRitualDescription != null && _currentRitualDescription.AvailableRequirement.Check(_player, _player.Context.Arguments))
            {
                _currentRitualDescription.StartReward.Award(_player, _player.Context.Arguments);
            }
        }

        // PORTED_RVA: 0x4e9e900
        private void Attach()
        {
            _selection.Selected += OnItemSelected;
            _container.Button.onClick.AddListener(OnButtonClick);
        }

        // PORTED_RVA: 0x4e9eb9c
        private void OnItemSelected(Selection<CommuneRitualsCardController> self, CommuneRitualsCardController olditem, CommuneRitualsCardController newitem)
        {
            if (newitem == this)
            {
                _manager.Player.AddStateTrigger(_description.Id);
            }
            else
            {
                _manager.Player.RemoveStateTrigger(_description.Id);
            }

            DrawSelected(newitem == this);
        }

        // PORTED_RVA: 0x4e9edc8
        private void OnButtonClick()
        {
            if (_currentRitualDescription != null && _currentRitualDescription.AvailableRequirement.Check(_player, _player.Context.Arguments))
            {
                _selection.Item = this;
            }
        }

        // PORTED_RVA: 0x4e9eed8
        public void SetRitual(CommuneRitualDescription ritualDescription)
        {
            _currentRitualDescription = ritualDescription;

            string firstIcon = _manager.References.ResourceViewDescriptions[_currentRitualDescription.FirstRewardResourceId].Icon;
            double firstAmount = _currentRitualDescription.FirstRewardCResourceAmount.Generate(_player, _player.Context.Arguments);
            _firstReward = (_manager.LoadManager.GetSprite(firstIcon), firstAmount.ToString());

            if (!string.IsNullOrEmpty(_currentRitualDescription.SecondRewardResourceId))
            {
                string secondIcon = _manager.References.ResourceViewDescriptions[_currentRitualDescription.SecondRewardResourceId].Icon;
                double secondAmount = _currentRitualDescription.SecondRewardResourceAmount.Generate(_player, _player.Context.Arguments);
                _secondReward = (_manager.LoadManager.GetSprite(secondIcon), secondAmount.ToString());
            }

            _container.SetImage(
                _manager.LoadManager.GetSprite(_currentRitualDescription.IconBackground),
                _manager.LoadManager.GetSprite(_currentRitualDescription.Icon));
            _container.SetAvailableState(_currentRitualDescription.AvailableRequirement.Check(_player, _player.Context.Arguments));
            _container.SetNameText(LocalizationManager.GetTermTranslation(_currentRitualDescription.NameTerm, true));
            _container.SetDescriptionText(LocalizationManager.GetTermTranslation(_currentRitualDescription.DescriptionTerm, true));
            _container.SetLockedDescriptionText(LocalizationManager.GetTermTranslation(_currentRitualDescription.LockDescriptionTerm, true));
            DrawRequiredWeapon();
            DrawResourceRewards();
        }

        // PORTED_RVA: 0x4e9ec24
        private void DrawSelected(bool isSelected)
        {
            if (_currentRitualDescription != null && _currentRitualDescription.AvailableRequirement.Check(_player, _player.Context.Arguments))
            {
                _container.SetSelectedState(isSelected, _startPrice.IsFree(_player));
            }
        }

        // PORTED_RVA: 0x4e9f41c
        private void DrawRequiredWeapon()
        {
            for (int i = 0; i < _currentRitualDescription.RequiredWeapons.Count && i < _container.WeaponCells.Length; i++)
            {
                string weaponId = _currentRitualDescription.RequiredWeapons[i];
                string spriteId = _manager.References.InventoryStackViews[weaponId].Sprite;
                SingleRewardInfo info = new SingleRewardInfo(weaponId, spriteId, 1.0, string.Empty, string.Empty);
                RewardCell cell = _container.WeaponCells[i];
                cell.Dispose();
                cell.Init(_manager, info);
                cell.Draw();
            }

            for (int i = _currentRitualDescription.RequiredWeapons.Count; i < _container.WeaponCells.Length; i++)
            {
                _container.WeaponCells[i].Dispose();
            }
        }

        // PORTED_RVA: 0x4e9f820
        private void DrawResourceRewards()
        {
            if (string.IsNullOrEmpty(_currentRitualDescription.SecondRewardResourceId))
            {
                _container.SetRewards(_firstReward);
            }
            else
            {
                _container.SetRewards(_firstReward, _secondReward);
            }
        }

        // PORTED_RVA: 0x4e9f870
        private void Detach()
        {
            _selection.Selected -= OnItemSelected;
            _container.Button.onClick.RemoveListener(OnButtonClick);
        }

        // PORTED_RVA: 0x4e9f980
        protected override void OnDeactivate()
        {
            _manager.Player.RemoveStateTrigger(_description.Id);
            foreach (RewardCell cell in _container.WeaponCells)
            {
                cell.Dispose();
            }
            Detach();
        }
    }
}
