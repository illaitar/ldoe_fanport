// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.MidSeasonContractsPanelModelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Dialogs.Midseasons
{
    public sealed class MidSeasonContractsPanelModelController
    {
        private const string CurrentActiveContractsId = "current_active_contracts";
        private const string CurrentUncollectedContractsId = "current_uncollected_contracts";
        private const string IsFreeRefreshId = "is_free_refresh";
        private readonly MidSeasonContractsPanelDescription _description;
        private readonly PlayerStorageModel _model;
        private readonly GameManager _manager;

        // PORTED_RVA: 0x4fb47f8
        public MidSeasonContractsPanelModelController(MidSeasonContractsPanelDescription description, PlayerStorageModel model, GameManager manager)
        {
            _description = description;
            _model = model;
            _manager = manager;
        }

        // PORTED_RVA: 0x4fb5aa0
        public IList<string> GenerateNewContracts()
        {
            IDictionary<int, string> uncollectedContracts = SaveUncollectedContracts();
            IList<string> activeContracts = GenerateNewActiveContracts(uncollectedContracts.Values);
            return GetShowContracts(activeContracts, uncollectedContracts);
        }

        // PORTED_RVA: 0x4fba4e8
        private static IList<string> GetShowContracts(IList<string> activeContracts, IDictionary<int, string> uncollectedContracts)
        {
            List<string> showContracts = new List<string>(3);
            for (int i = 0; i < activeContracts.Count; i++)
            {
                if (uncollectedContracts.TryGetValue(i, out string contract))
                {
                    showContracts.Add(contract);
                }
                else
                {
                    showContracts.Add(activeContracts[i]);
                }
            }

            return showContracts;
        }

        // PORTED_RVA: 0x4fb4eec
        public IList<string> GetCurrentShowContracts()
        {
            IList<string> activeContracts = _model.PropertiesNode.GetStringList(CurrentActiveContractsId);
            IDictionary<int, string> uncollectedContracts = _model.PropertiesNode.GetDictionaryIntString(CurrentUncollectedContractsId);
            return GetShowContracts(activeContracts, uncollectedContracts);
        }

        // PORTED_RVA: 0x4fba080
        private IList<string> GenerateNewActiveContracts(ICollection<string> uncollectedContractsValues)
        {
            List<string> activeContracts = _model.PropertiesNode.GetStringList(CurrentActiveContractsId);
            HashSet<string> filter = new HashSet<string>(activeContracts);
            filter.UnionWith(uncollectedContractsValues);
            activeContracts.Clear();
            foreach (string contract in _description.GetNewRandomContracts(filter, _manager.Player, _manager.EntityContext.Arguments))
            {
                activeContracts.Add(contract);
            }

            _model.SetProperty(CurrentActiveContractsId, activeContracts);
            return activeContracts;
        }

        // PORTED_RVA: 0x4fb9ffc
        private IDictionary<int, string> SaveUncollectedContracts()
        {
            IDictionary<int, string> uncollectedContracts = GetUncollectedContracts();
            _model.SetProperty(CurrentUncollectedContractsId, uncollectedContracts);
            return uncollectedContracts;
        }

        // PORTED_RVA: 0x4fb584c
        public IDictionary<int, string> GetUncollectedContracts()
        {
            List<string> activeContracts = _model.PropertiesNode.GetStringList(CurrentActiveContractsId);
            IDictionary<int, string> uncollectedContracts = _model.PropertiesNode.GetDictionaryIntString(CurrentUncollectedContractsId);
            for (int i = 0; i < activeContracts.Count; i++)
            {
                string contractId = activeContracts[i];
                if (!string.IsNullOrEmpty(contractId))
                {
                    MidSeasonContractCardDescription contractDescription = _description.ContractsDescription[contractId];
                    if (_manager.Player.QuestsCollection.IsQuestComplete(contractDescription.QuestId) && !IsAwarded(contractId))
                    {
                        uncollectedContracts[i] = contractId;
                    }
                }
            }

            return uncollectedContracts;
        }

        // PORTED_RVA: 0x4fb63dc
        public bool HasUncollectedContracts()
        {
            return GetUncollectedContracts().Count > 0;
        }

        // PORTED_RVA: 0x4fb6490
        public bool IsFreeRefresh()
        {
            return _model.PropertiesNode.GetBool(IsFreeRefreshId);
        }

        // PORTED_RVA: 0x4fb6a3c
        public void ProceedResetTimer()
        {
            _model.SetProperty(IsFreeRefreshId, true);
        }

        // PORTED_RVA: 0x4fb64ec
        public void ProceedFreeRefresh()
        {
            _model.SetProperty(IsFreeRefreshId, false);
        }

        // PORTED_RVA: 0x4fba784
        private void SaveUpdatedContract(string contract)
        {
            IDictionary<int, string> uncollectedContracts = _model.PropertiesNode.GetDictionaryIntString(CurrentUncollectedContractsId);
            int keyToRemove = -1;
            foreach (KeyValuePair<int, string> pair in uncollectedContracts)
            {
                if (pair.Value.Equals(contract))
                {
                    keyToRemove = pair.Key;
                    break;
                }
            }

            if (keyToRemove >= 0)
            {
                uncollectedContracts.Remove(keyToRemove);
            }

            _model.SetProperty(CurrentUncollectedContractsId, uncollectedContracts);
        }

        // PORTED_RVA: 0x4fb0e94
        public void SetFinishedContractRewards(string contractId, List<string> resourceIds, List<string> rewardsIcons, List<double> rewardsAmounts)
        {
            IDictionary<string, object> finishedContracts = _model.PropertiesNode.GetOrCreateNode("finished_contracts");
            IDictionary<string, object> contractNode = finishedContracts.GetOrCreateNode(contractId);
            contractNode["resource_ids"] = resourceIds;
            contractNode["icons"] = rewardsIcons;
            contractNode["amounts"] = rewardsAmounts;
            finishedContracts[contractId] = contractNode;
            _model.SetProperty("finished_contracts", finishedContracts);
        }

        // PORTED_RVA: 0x4fb0358
        public bool IsAwarded(string contractId)
        {
            return _model.PropertiesNode.TryGetNode("contracts_awards").GetBool(contractId);
        }

        // PORTED_RVA: 0x4fb0204
        public void SetAwarded(string contractId, bool awarded)
        {
            IDictionary<string, object> awardsNode = _model.PropertiesNode.GetOrCreateNode("contracts_awards");
            awardsNode[contractId] = awarded;
            _model.SetProperty("contracts_awards", awardsNode);
            if (awarded)
            {
                SaveUpdatedContract(contractId);
            }
        }

        // PORTED_RVA: 0x4fb2848
        public (bool, List<string>, List<string>, List<double>) GetFinishedContractRewards(string contractId)
        {
            if (_model.PropertiesNode.ContainsKey("finished_contracts"))
            {
                IDictionary<string, object> finishedContracts = _model.PropertiesNode.TryGetNode("finished_contracts");
                if (finishedContracts.ContainsKey(contractId))
                {
                    IDictionary<string, object> contractNode = finishedContracts.TryGetNode(contractId);
                    return (
                        true,
                        contractNode.GetStringList("resource_ids"),
                        contractNode.GetStringList("icons"),
                        contractNode.GetDoubleList("amounts"));
                }
            }

            return (false, new List<string>(0), new List<string>(0), new List<double>(0));
        }

        // PORTED_RVA: 0x4fb5e20
        public void ClearFinishedContractRewards()
        {
            _model.PropertiesNode.Remove("finished_contracts");
        }

        // PORTED_RVA: 0x4fb4858
        public bool CheckIfTimeIsExpired(MidSeasonContractsPanelDescription description)
        {
            double resetTs = description.ResetTsAmount.Generate(_manager.Player);
            if (resetTs - _manager.TsNow.Now > 0.0)
            {
                return false;
            }

            return description.GenerateNewContractsRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4fb095c
        public void AwardContract(string contractId)
        {
            SetAwarded(contractId, true);
            MidSeasonContractCardDescription contractDescription = _description.ContractsDescription[contractId];
            SingleRewardInfo rewardInfo = contractDescription.CompleteRewards.First().GetInfo(_manager).FirstOrDefault();
            foreach (IReward reward in contractDescription.CompleteRewards)
            {
                reward.Award(_manager.Player, _manager.EntityContext.Arguments);
            }

            SendAnalyticsOfRewarded(contractDescription, rewardInfo);
            _description.GetRewardButtonClickedReward?.Award(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4fbab4c
        private void SendAnalyticsOfRewarded(MidSeasonContractCardDescription midSeasonContractCardDescription, SingleRewardInfo rewardInfo)
        {
            _manager.AnalyticsManager.CustomTrack(
                true,
                true,
                "event_calendar",
                "contract_complete",
                midSeasonContractCardDescription.Id,
                (int)rewardInfo.Amount,
                rewardInfo.Id);
        }
    }
}
