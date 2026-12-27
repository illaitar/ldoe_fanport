// PORTED_CLASS: Assets.Core.Game.Dialogs.BirthdayWindow.BirthdayDialogModelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Dialogs.BirthdayWindow
{
    public sealed class BirthdayDialogModelController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly PlayerStorageModel _storageModel;
        private readonly BirthdayDialogDescription _description;
        private readonly BirthdayDialogModelView _modelView;
        private readonly IDictionary<BirthdayDialogCard, IRewardInfoModel> _cardModelAssociations;
        private readonly IList<BirthdayDialogCard> _birthdayCards;
        private readonly IDictionary<string, int> _savedPositions;
        private readonly IDictionary<string, IRewardInfoModel> _itemModels;
        private bool _claimedCardsShuffled;
        private BirthdayDialogCard _lastOpenedCard;
        private bool _needToReset;
        private bool _rerollButtonClicked;

        // PORTED_RVA: 0x529bf2c
        public BirthdayDialogModelController(GameManager manager, PlayerStorageModel storageModel, BirthdayDialogDescription description, BirthdayDialogModelView modelView, BirthdayDialogContainer container)
        {
            _manager = manager;
            _storageModel = storageModel;
            _description = description;
            _modelView = modelView;
            _savedPositions = GetSavedPositions(container);
            _cardModelAssociations = new Dictionary<BirthdayDialogCard, IRewardInfoModel>(container.BirthdayCardContainers.Count);
            _birthdayCards = new List<BirthdayDialogCard>(container.BirthdayCardContainers.Count);
            _itemModels = new Dictionary<string, IRewardInfoModel>(_description.PanelRewards.Count);
            SingleRewardInfoSerializer infoSerializer = new SingleRewardInfoSerializer(_storageModel, _manager);
            foreach (KeyValuePair<string, IReward> kvp in _description.PanelRewards)
            {
                _itemModels[kvp.Key] = new RewardInfoModel(kvp.Key, 0, kvp.Value, _storageModel, infoSerializer, _manager);
            }
            foreach (BirthdayDialogCardContainer cardContainer in container.BirthdayCardContainers)
            {
                _birthdayCards.Add(new BirthdayDialogCard(_manager, _modelView, cardContainer, _itemModels));
            }
        }

        // PORTED_RVA: 0x52a0ce4
        protected override void OnActivate()
        {
            foreach (BirthdayDialogCard card in _birthdayCards)
            {
                card.Activate();
            }

            if (_itemModels.Values.All(m => m.Claimed))
            {
                RefreshModels();
            }

            if (_savedPositions.Count == 0)
            {
                SetRandomCellsToModels(_birthdayCards, _itemModels.Values);
            }
            else
            {
                DrawFromSavedPositions();
            }

            Attach();
        }

        // PORTED_RVA: 0x52a186c
        private void DrawFromSavedPositions()
        {
            foreach (KeyValuePair<string, int> kvp in _savedPositions)
            {
                BirthdayDialogCard card = _birthdayCards[kvp.Value];
                IRewardInfoModel model = _itemModels[kvp.Key];
                _cardModelAssociations[card] = model;
                card.SetupModel(model);
            }
        }

        // PORTED_RVA: 0x52a1eec
        private void OnCellClicked(BirthdayDialogCard card)
        {
            string rewardId = _description.RandomSelector.CalculateRandomRewardId(_manager.Player, _manager.EntityContext.Arguments);
            IRewardInfoModel targetModel = _itemModels[rewardId];
            _savedPositions[targetModel.Id] = _birthdayCards.IndexOf(card);
            IRewardInfoModel previousModel = _cardModelAssociations[card];
            BirthdayDialogCard existingCard = _cardModelAssociations.FirstOrDefault(kvp => kvp.Value == targetModel).Key;
            _cardModelAssociations[card] = targetModel;
            if (existingCard != null)
            {
                _cardModelAssociations[existingCard] = previousModel;
            }

            int claimedCount = _itemModels.Values.Count(m => m.Claimed);
            int totalCount = _itemModels.Count;
            if (claimedCount < totalCount - 1)
            {
                card.AnimateClaimReward(CheckAllItemsClaimed);
            }
            else
            {
                card.AnimateLastClaim(CheckAllItemsClaimed);
            }

            targetModel.ClaimReward(_manager.Player, _manager.GetNewArgs());
            int rarity = targetModel.RewardInfo != null ? targetModel.RewardInfo.Rarity : 0;
            string sound = rarity >= 0 && rarity < _description.RewardSoundsPerRarity.Count
                ? _description.RewardSoundsPerRarity[rarity]
                : _description.DefaultRewardSound;
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound(sound);
            }

            card.SetupModel(targetModel, claimedCount < totalCount - 1);
            SetRandomCellsToModels(
                _birthdayCards.Where(cardItem => !_cardModelAssociations[cardItem].Claimed),
                _itemModels.Values.Where(itemModel => !itemModel.Claimed));
            _description.OpenPanelReward.Award(_manager.Player, _manager.EntityContext.Arguments);
            _lastOpenedCard = card;
        }

        // PORTED_RVA: 0x52a11f8
        private void SetRandomCellsToModels(IEnumerable<BirthdayDialogCard> unclaimedCards, IEnumerable<IRewardInfoModel> models, bool isAnimated = true)
        {
            List<IRewardInfoModel> shuffled = models.OrderBy(i => UnityEngine.Random.value).ToList();
            int index = 0;
            foreach (BirthdayDialogCard card in unclaimedCards)
            {
                IRewardInfoModel model = shuffled[index];
                card.SetupModel(model, isAnimated);
                _cardModelAssociations[card] = model;
                _savedPositions[model.Id] = _birthdayCards.IndexOf(card);
                index++;
            }
            _storageModel.SetProperty("current_card_positions", _savedPositions);
        }

        // PORTED_RVA: 0x52a32e0
        private void CheckAllItemsClaimed(BirthdayDialogCard card)
        {
            if (_lastOpenedCard == card && _itemModels.Values.All(m => m.Claimed))
            {
                _needToReset = true;
                _modelView.CallItemsReset();
            }
        }

        // PORTED_RVA: 0x529cbe8
        public void RefreshModels()
        {
            foreach (string randomId in _description.RewardsRandomIds.Values)
            {
                _manager.Player.RandomModels[randomId].GetValue01();
            }
            _description.ResetTakenRewardsReward.Award(_manager.Player, _manager.EntityContext.Arguments);
            foreach (IRewardInfoModel model in _itemModels.Values)
            {
                model.ResetClaimed(_manager.GetNewArgs());
            }
            foreach (IRewardInfoModel model in _itemModels.Values)
            {
                model.ResetInfo(_manager, _manager.GetNewArgs());
            }
            SetRandomCellsToModels(_birthdayCards, _itemModels.Values, false);
        }

        // PORTED_RVA: 0x52a34c8
        private void RerollItems()
        {
            foreach (KeyValuePair<string, string> kvp in _description.RewardsRandomIds)
            {
                if (!_itemModels[kvp.Key].Claimed)
                {
                    _manager.Player.RandomModels[kvp.Value].GetValue01();
                }
            }
            foreach (IRewardInfoModel model in _itemModels.Values)
            {
                if (!model.Claimed)
                {
                    model.ResetInfo(_manager, _manager.GetNewArgs());
                }
            }
            SetRandomCellsToModels(
                _birthdayCards.Where(c => !_cardModelAssociations[c].Claimed),
                _itemModels.Values.Where(m => !m.Claimed),
                false);
        }

        // PORTED_RVA: 0x52a3ed0
        private void OnRefreshedItemsHalfAnimated(BirthdayDialogCard card)
        {
            if (_rerollButtonClicked)
            {
                RerollItems();
                _rerollButtonClicked = false;
            }
            else if (_needToReset)
            {
                RefreshModels();
                _needToReset = false;
            }
        }

        // PORTED_RVA: 0x52a3f0c
        private void OnFirstStageAnimationEnded()
        {
            if (_claimedCardsShuffled)
            {
                return;
            }
            _claimedCardsShuffled = true;
            SetRandomCellsToModels(_birthdayCards, _itemModels.Values, false);
            foreach (KeyValuePair<BirthdayDialogCard, IRewardInfoModel> kvp in _cardModelAssociations)
            {
                if (kvp.Value.Claimed)
                {
                    kvp.Key.AnimateClaimedBackFlip();
                }
            }
        }

        // PORTED_RVA: 0x52a42fc
        private void OnOpenButtonClicked()
        {
            _claimedCardsShuffled = false;
        }

        // PORTED_RVA: 0x52a4304
        private void OnRerollButtonClicked()
        {
            _rerollButtonClicked = true;
        }

        // PORTED_RVA: 0x52a4310
        private void OnTimerReset()
        {
            _needToReset = true;
        }

        // PORTED_RVA: 0x52a1cf0
        private void Attach()
        {
            _modelView.OnItemClicked += OnCellClicked;
            _modelView.TimerReset += OnTimerReset;
            _modelView.RerollButtonClicked += OnRerollButtonClicked;
            _modelView.OpenButtonClicked += OnOpenButtonClicked;
            _modelView.FirstStageAnimationEnded += OnFirstStageAnimationEnded;
            _modelView.RefreshedItemsHalfAnimated += OnRefreshedItemsHalfAnimated;
        }

        // PORTED_RVA: 0x52a4468
        private void Detach()
        {
            _modelView.OnItemClicked -= OnCellClicked;
            _modelView.TimerReset -= OnTimerReset;
            _modelView.RerollButtonClicked -= OnRerollButtonClicked;
            _modelView.OpenButtonClicked -= OnOpenButtonClicked;
            _modelView.FirstStageAnimationEnded -= OnFirstStageAnimationEnded;
            _modelView.RefreshedItemsHalfAnimated -= OnRefreshedItemsHalfAnimated;
        }

        // PORTED_RVA: 0x52a09a8
        private IDictionary<string, int> GetSavedPositions(BirthdayDialogContainer container)
        {
            if (_storageModel.PropertiesNode.GetValue("current_card_positions", new Dictionary<string, int>(container.BirthdayCardContainers.Count)) is IDictionary<string, int> saved)
            {
                return saved;
            }

            if (_storageModel.PropertiesNode.TryGetValue("current_card_positions", out object rawObj))
            {
                IDictionary<string, object> rawDict = (IDictionary<string, object>)rawObj;
                Dictionary<string, int> result = new Dictionary<string, int>(rawDict.Count);
                foreach (KeyValuePair<string, object> kvp in rawDict)
                {
                    result[kvp.Key] = Convert.ToInt32(kvp.Value, CultureInfo.InvariantCulture);
                }
                return result;
            }

            return new Dictionary<string, int>();
        }

        // PORTED_RVA: 0x529e77c
        public bool CheckLastClosedCard()
        {
            return _itemModels.Values.Count(m => m.Claimed) >= _itemModels.Count - 1;
        }

        // PORTED_RVA: 0x52a47b0
        protected override void OnDeactivate()
        {
            Detach();
            _storageModel.SetProperty("current_card_positions", _savedPositions);
            foreach (BirthdayDialogCard card in _birthdayCards)
            {
                card.Deactivate();
            }
        }
    }
}
