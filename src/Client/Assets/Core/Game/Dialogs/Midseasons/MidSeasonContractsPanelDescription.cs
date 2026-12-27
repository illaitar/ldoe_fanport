// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.MidSeasonContractsPanelDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Extensions;

namespace Assets.Core.Game.Dialogs.Midseasons
{
    public sealed class MidSeasonContractsPanelDescription : Description
    {
        private readonly IDictionary<string, IList<MidSeasonContractPoolItemDescription>> _contractsPool;

        // PORTED_RVA: 0x4fb7988
        private string RandomId { get; }
        // PORTED_RVA: 0x4fb7990
        public IList<string> ContractRewardRandomIds { get; }
        // PORTED_RVA: 0x4fb7998
        public ISyncPriceAction RefreshSyncAction { get; }
        // PORTED_RVA: 0x4fb79a0
        public int PanelIndexOnShopHide { get; }
        // PORTED_RVA: 0x4fb79a8
        public IAmount ResetTsAmount { get; }
        // PORTED_RVA: 0x4fb79b0
        public IReward ResetTimerReward { get; }
        // PORTED_RVA: 0x4fb79b8
        public IReward PayRefreshReward { get; }
        // PORTED_RVA: 0x4fb79c0
        public IReward GetRewardButtonClickedReward { get; }
        // PORTED_RVA: 0x4fb79c8
        public IRequirement GenerateNewContractsRequirement { get; }
        // PORTED_RVA: 0x4fb79d0
        public IRequirement PlayerPremiumRequirement { get; }
        // PORTED_RVA: 0x4fb79d8
        public string RefreshButtonRestrictionTerm { get; }
        // PORTED_RVA: 0x4fb79e0
        public IDictionary<string, MidSeasonContractWeatherDescription> WeatherDescriptions { get; }
        // PORTED_RVA: 0x4fb79e8
        public IDictionary<string, MidSeasonContractCardDescription> ContractsDescription { get; }

        // PORTED_RVA: 0x4fb79f0
        public MidSeasonContractsPanelDescription(GameManager manager, string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            WeatherDescriptions = new Dictionary<string, MidSeasonContractWeatherDescription>();
            ContractsDescription = new Dictionary<string, MidSeasonContractCardDescription>();
            _contractsPool = new Dictionary<string, IList<MidSeasonContractPoolItemDescription>>();

            RandomId = descrNode.GetString("random_id", "");
            ContractRewardRandomIds = descrNode.GetStringList("contract_reward_random_ids");
            RefreshSyncAction = manager.References.SyncActions[descrNode.GetString("refresh_sync_action_id", "")];
            PanelIndexOnShopHide = descrNode.GetInt("panel_index_on_shop_hide", 0);
            GenerateNewContractsRequirement = manager.References.Requirements[descrNode.GetString("generate_new_contracts_requirement_id", "")].Requirement;
            PlayerPremiumRequirement = manager.References.Requirements[descrNode.GetString("player_premium_requirement_id", "")].Requirement;
            ResetTimerReward = manager.References.Rewards[descrNode.GetString("reset_time_reward_id", "null")].Reward;
            PayRefreshReward = manager.References.Rewards[descrNode.GetString("refresh_reward_id", "null")].Reward;
            GetRewardButtonClickedReward = manager.References.Rewards[descrNode.GetString("get_reward_button_clicked_reward", "null")].Reward;
            ResetTsAmount = manager.References.Amounts[descrNode.GetString("reset_time_amount_id", "1")].Amount;
            RefreshButtonRestrictionTerm = descrNode.GetString("refresh_button_restriction_term", "");

            IDictionary<string, object> weatherPool = descrNode.TryGetNode("weather_descriptions_pool");
            foreach (string key in weatherPool.Keys)
            {
                WeatherDescriptions.Add(key, new MidSeasonContractWeatherDescription(key, weatherPool.TryGetNode(key)));
            }

            IDictionary<string, object> contractsDescriptionsPool = descrNode.TryGetNode("contracts_descriptions_pool");
            foreach (string key in contractsDescriptionsPool.Keys)
            {
                ContractsDescription.Add(key, new MidSeasonContractCardDescription(key, contractsDescriptionsPool.TryGetNode(key)));
            }

            IDictionary<string, object> contractsPool = descrNode.TryGetNode("contracts_pool");
            foreach (string key in contractsPool.Keys)
            {
                List<MidSeasonContractPoolItemDescription> items = new List<MidSeasonContractPoolItemDescription>();
                foreach (IDictionary<string, object> itemNode in contractsPool.GetNodeList(key))
                {
                    items.Add(new MidSeasonContractPoolItemDescription(itemNode));
                }

                _contractsPool.Add(key, items);
            }
        }

        // PORTED_RVA: 0x4fb8fb8
        public IEnumerable<string> GetNewRandomContracts(ICollection<string> contractsFilter, IEntity entity, IArguments arguments = default)
        {
            foreach (string difficulty in _contractsPool.Keys)
            {
                yield return GetRandomContract(difficulty, contractsFilter, entity, arguments);
            }
        }

        // PORTED_RVA: 0x4fb90b8
        private string GetRandomContract(string difficulty, ICollection<string> filter, IEntity entity, IArguments arguments = default)
        {
            List<MidSeasonContractPoolItemDescription> pool = new List<MidSeasonContractPoolItemDescription>();
            float totalWeight = 0f;
            foreach (MidSeasonContractPoolItemDescription item in _contractsPool[difficulty])
            {
                if (!filter.Contains(item.ContractId) && item.Requirement.Check(entity, arguments))
                {
                    pool.Add(item);
                    totalWeight += (float)item.Weight.Generate(entity, arguments);
                }
            }

            float roll = entity.Context.Player.Get<RandomModels>("randoms")[RandomId].FromRange(0f, 1f, true);
            float accWeight = 0f;
            for (int i = 0; i < pool.Count; i++)
            {
                MidSeasonContractPoolItemDescription item = pool[i];
                accWeight += (float)item.Weight.Generate(entity, arguments);
                if (accWeight / totalWeight >= roll)
                {
                    return item.ContractId;
                }
            }

            return _contractsPool[difficulty].FirstOrDefault(des => !filter.Contains(des.ContractId))?.ContractId;
        }
    }
}
