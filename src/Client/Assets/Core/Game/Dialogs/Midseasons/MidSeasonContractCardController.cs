// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.MidSeasonContractCardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Midseasons.CellsControllers;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;
using Assets.Core.Models.Resources;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Midseasons
{
    public sealed class MidSeasonContractCardController
    {
        private readonly MidSeasonContractCardContainer _container;
        private readonly GameManager _manager;
        private readonly MidSeasonContractsPanelModelController _modelController;
        private MidSeasonContractCardDescription _description;
        private IDictionary<string, MidSeasonContractWeatherDescription> _weatherDescriptions;
        private bool _inited;
        private bool _isPlayerPremium;
        private int _difficulty;
        private MidSeasonContractsPanelDescription _panelDescription;
        private QuestsCollection _questsCollection;

        // PORTED_RVA: 0x4faecf0
        public MidSeasonContractCardController(GameManager manager, MidSeasonContractCardContainer container, MidSeasonContractsPanelModelController modelController)
        {
            _manager = manager;
            _container = container;
            _modelController = modelController;
        }

        // PORTED_RVA: 0x4faed50
        public void Init(MidSeasonContractCardDescription description, MidSeasonContractsPanelDescription panelDescription, int difficulty, bool isPlayerPremium)
        {
            if (_inited)
            {
                return;
            }

            _inited = true;
            _description = description;
            _panelDescription = panelDescription;
            _weatherDescriptions = panelDescription.WeatherDescriptions;
            _questsCollection = _manager.Player.QuestsCollection;
            _difficulty = difficulty;
            _isPlayerPremium = isPlayerPremium;
            ActivateQuest();
            SetupStaticView();
            GenerateRewardsView();
            UpdateRewardsView();
            UpdateQuestView();
            UpdateContractState();
            _container.Animation.Play();
            Attach();
        }

        // PORTED_RVA: 0x4faee4c
        private void ActivateQuest()
        {
            if (_questsCollection.ContainsQuest(_description.QuestId))
            {
                return;
            }

            _modelController.SetAwarded(_description.Id, false);
            _questsCollection.StartNewQuest(_description.QuestId);
            if (!_questsCollection.ContainsQuest(_description.QuestId))
            {
                return;
            }

            foreach (string weatherId in _description.Weathers)
            {
                MidSeasonContractWeatherDescription weather = _weatherDescriptions[weatherId];
                _manager.References.Rewards[weather.RewardId].Reward.Award(_manager.Player, _manager.EntityContext.Arguments);
            }
        }

        // PORTED_RVA: 0x4faf3cc
        private void SetupStaticView()
        {
            _container.AvatarIcon.sprite = _manager.LoadManager.GetSprite(_description.QuestPictureId);
            _container.LabelText.Term = _description.LabelTerm;
            _container.DescriptionText.Term = _description.DescriptionTerm;
            _container.RarityState.State = _description.RarityState;
            _container.DifficultyState.State = _difficulty;
            SetupWeatherItems();
        }

        // PORTED_RVA: 0x4faf4c0
        private void GenerateRewardsView()
        {
            if (_modelController.IsAwarded(_description.Id))
            {
                FillFinishedContractRewardsFromSave();
                return;
            }

            for (int i = 0; i < _description.CompleteRewards.Count; i++)
            {
                IReward reward = _description.CompleteRewards[i];
                SetRewardItemForIndex(i, reward.GetInfo(_manager), reward);
            }
        }

        // PORTED_RVA: 0x4faf7d8
        private void UpdateRewardsView()
        {
            for (int i = 0; i < _container.RewardItems.Count; i++)
            {
                ContractCellRewardController rewardItem = _container.RewardItems[i];
                if (i < _description.CompleteRewards.Count)
                {
                    rewardItem.Show();
                    bool isLast = i == _description.CompleteRewards.Count - 1;
                    rewardItem.UpdateStates(isLast ? 1 : 0, GetRewardCondition(isLast));
                }
                else
                {
                    rewardItem.Hide();
                }
            }
        }

        // PORTED_RVA: 0x4fafad4
        private void UpdateQuestView()
        {
            if (!_questsCollection.ActiveQuests.TryGetValue(_description.QuestId, out IQuest quest))
            {
                _container.QuestCountText.text = string.Empty;
                return;
            }

            double cur = _description.QuestCurrentCounterAmount.Generate(_manager.Player, _manager.EntityContext.Arguments);
            double max = Math.Round(_description.QuestMaxCounterAmount.Generate(_manager.Player, _manager.EntityContext.Arguments));
            _container.QuestCountText.text = string.Format("{0} / {1}", cur, (int)max);
            _container.QuestCountState.State = quest.State == QuestNodeState.Completed ? 1 : 0;
        }

        // PORTED_RVA: 0x4faff10
        private void UpdateContractState()
        {
            if (!_questsCollection.ActiveQuests.TryGetValue(_description.QuestId, out IQuest quest))
            {
                _container.ContractState.State = _modelController.IsAwarded(_description.Id) ? 2 : 0;
                return;
            }

            if (_modelController.IsAwarded(_description.Id))
            {
                _container.ContractState.State = 2;
                return;
            }

            _container.ContractState.State = quest.State == QuestNodeState.Completed ? 1 : 0;
        }

        // PORTED_RVA: 0x4fb0100
        private void Attach()
        {
            _container.GetRewardButton.onClick.AddListener(OnGetRewardButtonClicked);
            AttachQuest();
            _questsCollection.CancelEvent += OnQuestCanceled;
        }

        // PORTED_RVA: 0x4fb03c4
        private void OnGetRewardButtonClicked()
        {
            if (!_questsCollection.IsQuestComplete(_description.QuestId) || _modelController.IsAwarded(_description.Id))
            {
                return;
            }

            SaveRewardInfoForFinishedContract();
            _modelController.AwardContract(_description.Id);
            UpdateQuestView();
            UpdateContractState();
            UpdateRewardsView();
        }

        // PORTED_RVA: 0x4fb0450
        private void SaveRewardInfoForFinishedContract()
        {
            List<string> resourceIds = new List<string>(3);
            List<string> rewardsIcons = new List<string>(3);
            List<double> rewardsAmounts = new List<double>(3);
            foreach (IReward reward in _description.CompleteRewards)
            {
                SingleRewardInfo info = reward.GetInfo(_manager).FirstOrDefault();
                if (info != null)
                {
                    resourceIds.Add(info.Id);
                    rewardsIcons.Add(info.SpriteId);
                    rewardsAmounts.Add(info.Amount);
                }
            }

            _modelController.SetFinishedContractRewards(_description.Id, resourceIds, rewardsIcons, rewardsAmounts);
        }

        // PORTED_RVA: 0x4fb1160
        private void SetupWeatherItems()
        {
            foreach (WeatherDialogItem item in _container.WeatherItems)
            {
                item.Dispose();
            }

            int count = Mathf.Clamp(_description.Weathers.Count, 0, _container.WeatherItems.Count);
            for (int i = 0; i < _container.WeatherItems.Count; i++)
            {
                WeatherDialogItem item = _container.WeatherItems[i];
                if (i < count)
                {
                    string weatherId = _description.Weathers[i];
                    MidSeasonContractWeatherDescription weather = _weatherDescriptions[weatherId];
                    item.Init(_manager, weatherId, weather.Icon, weather.TooltipName, weather.TooltipDescription, weather.WeatherShiningState);
                    item.Show();
                }
                else
                {
                    item.Hide();
                }
            }
        }

        // PORTED_RVA: 0x4fb16f0
        private int GetRewardCondition(bool isPremiumReward)
        {
            if (!_isPlayerPremium && isPremiumReward)
            {
                return 3;
            }

            if (_modelController.IsAwarded(_description.Id))
            {
                return 2;
            }

            return _questsCollection.IsQuestComplete(_description.QuestId) ? 1 : 0;
        }

        // PORTED_RVA: 0x4fb1768
        private void FillFinishedContractRewardsFromSave()
        {
            (bool found, List<string> resourceIds, List<string> icons, List<double> amounts) = _modelController.GetFinishedContractRewards(_description.Id);
            if (!found)
            {
                foreach (ContractCellRewardController item in _container.RewardItems)
                {
                    item.Init(_manager, "empty", Array.Empty<object>());
                }
                return;
            }

            for (int i = 0; i < icons.Count; i++)
            {
                ContractCellRewardController item = _container.RewardItems[i];
                string viewId = _description.CompleteRewards[i].ViewId;
                string resourceId = resourceIds[i];
                if (_manager.References.InventoryStacks.ContainsKey(resourceId))
                {
                    IInventoryStack stack = _manager.References.GetInventoryStack(resourceId, (int)Math.Round(amounts[i]));
                    item.Init(_manager, viewId, stack);
                }
                else if (_manager.Player.Resources.TryGetValue(resourceId, out IResource _))
                {
                    SingleRewardInfo info = new SingleRewardInfo(resourceId, icons[i], amounts[i], string.Empty, string.Empty, null, true);
                    item.Init(_manager, viewId, info);
                }
                else
                {
                    item.Init(_manager, "empty", Array.Empty<object>());
                }
            }
        }

        // PORTED_RVA: 0x4fb1f9c
        private void SetRewardItemForIndex(int index, IEnumerable<SingleRewardInfo> infos, IReward completeReward)
        {
            ContractCellRewardController item = _container.RewardItems[index];
            item.Dispose();
            foreach (SingleRewardInfo info in infos)
            {
                if (_manager.References.InventoryStacks.ContainsKey(info.Id))
                {
                    IInventoryStack stack = _manager.References.GetInventoryStack(info.Id, (int)Math.Round(info.Amount));
                    item.Init(_manager, completeReward.ViewId, stack);
                }
                else if (_manager.Player.Resources.TryGetValue(info.Id, out IResource _))
                {
                    item.Init(_manager, completeReward.ViewId, info);
                }
                else
                {
                    item.Init(_manager, "empty", Array.Empty<object>());
                }
            }
        }

        // PORTED_RVA: 0x4fb2ae0
        private void OnQuestStateChanged(string questId)
        {
            UpdateQuestView();
            UpdateRewardsView();
            UpdateContractState();
        }

        // PORTED_RVA: 0x4fb2b00
        private void OnQuestStateChanged(string questId, string taskId)
        {
            UpdateQuestView();
            UpdateRewardsView();
            UpdateContractState();
        }

        // PORTED_RVA: 0x4fb2b04
        private void AttachQuest()
        {
            if (!_questsCollection.ActiveQuests.TryGetValue(_description.QuestId, out IQuest quest))
            {
                return;
            }

            quest.QuestStartedEvent += OnQuestStateChanged;
            quest.QuestFinishedEvent += OnQuestStateChanged;
            quest.QuestCanceledEvent += OnQuestStateChanged;
            quest.TaskStartedEvent += OnQuestStateChanged;
            quest.TaskFinishedEvent += OnQuestStateChanged;
            quest.TaskChangedEvent += OnQuestStateChanged;
        }

        // PORTED_RVA: 0x4fb2f5c
        private void OnQuestCanceled(IQuest quest)
        {
            if (quest.Id != _description.QuestId)
            {
                return;
            }

            DetachQuest();
        }

        // PORTED_RVA: 0x4fb302c
        private void DetachQuest()
        {
            if (!_questsCollection.ActiveQuests.TryGetValue(_description.QuestId, out IQuest quest))
            {
                return;
            }

            quest.QuestStartedEvent -= OnQuestStateChanged;
            quest.QuestFinishedEvent -= OnQuestStateChanged;
            quest.QuestCanceledEvent -= OnQuestStateChanged;
            quest.TaskStartedEvent -= OnQuestStateChanged;
            quest.TaskFinishedEvent -= OnQuestStateChanged;
            quest.TaskChangedEvent -= OnQuestStateChanged;
        }

        // PORTED_RVA: 0x4fb3484
        private void Detach()
        {
            if (_container != null)
            {
                _container.GetRewardButton.onClick.RemoveListener(OnGetRewardButtonClicked);
            }

            DetachQuest();
            _questsCollection.CancelEvent -= OnQuestCanceled;
        }

        // PORTED_RVA: 0x4fb35c4
        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }

            _inited = false;
            Detach();
            foreach (ContractCellRewardController item in _container.RewardItems)
            {
                item.Dispose();
            }

            foreach (WeatherDialogItem item in _container.WeatherItems)
            {
                item.Dispose();
            }

            _description = null;
        }
    }
}
