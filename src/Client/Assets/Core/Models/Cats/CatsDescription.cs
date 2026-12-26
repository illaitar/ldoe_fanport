// PORTED_CLASS: Assets.Core.Models.Cats.CatsDescription
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Inventory.CatHouse;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Extensions;

namespace Assets.Core.Models.Cats
{
    public class CatsDescription : global::Assets.Core.Models.Description.Description
    {
        public readonly List<string> DefaultCatNamesMale;
        public readonly List<string> DefaultCatNamesFemale;
        public readonly (int Min, int Max)[] RankExperienceRanges;
        public readonly List<int> RewardChances;
        public readonly Dictionary<int, Dictionary<string, IWeightReward>> RewardsByRank;
        public readonly Dictionary<string, CatGenerationData> GenerationData;
        public readonly string KittenRandom;
        public readonly List<string> KittenPerksRandomsByRank;
        public readonly string KittenExperienceRandom;
        public readonly List<CatBreedDescription> CatBreeds;
        public readonly Dictionary<int, string> CatColorIcons;
        public readonly List<FishGroupInfoDescription> FishGroups;
        public readonly IAmount KittenGrowTimer;
        public readonly IAmount KittenSkipByAdsTimeAmount;
        public readonly Dictionary<string, IAmount> KittenFeedStacks;
        public IInventoriesGetter FeedKittenAutofillInventoriesGetter;

        // PORTED_RVA: 0x5e637a8, 0x5e637b0
        public IReward AddCatReward { get; private set; }

        // PORTED_RVA: 0x5e637b8, 0x5e637c0
        public IReward CrossbreedReward { get; private set; }

        // PORTED_RVA: 0x5e637c8, 0x5e637d0
        public IReward SendCatToWorkReward { get; private set; }

        // PORTED_RVA: 0x5e637d8, 0x5e637e0
        public IReward FeedKittenReward { get; private set; }

        // PORTED_RVA: 0x5e637e8, 0x5e637f0
        public IReward GrowKittenReward { get; private set; }

        // PORTED_RVA: 0x5e637f8
        public CatsDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            KittenFeedStacks = new Dictionary<string, IAmount>();

            IDictionary<string, object> defaultNamesNode = descrNode.GetNode("default_cat_names");
            DefaultCatNamesMale = defaultNamesNode.GetStringList("male");
            DefaultCatNamesFemale = defaultNamesNode.GetStringList("female");

            IList<IDictionary<string, object>> rankRangesNodes = descrNode.GetNodeList("rank_exp_ranges");
            RankExperienceRanges = new (int Min, int Max)[rankRangesNodes.Count];
            for (int i = 0; i < rankRangesNodes.Count; i++)
            {
                IDictionary<string, object> rangeNode = rankRangesNodes[i];
                RankExperienceRanges[i] = (rangeNode.GetInt("min", 0), rangeNode.GetInt("max", 0));
            }

            RewardChances = descrNode.GetIntList("reward_chances");

            IDictionary<string, object> rewardsNode = descrNode.GetNode("rewards");
            RewardsByRank = new Dictionary<int, Dictionary<string, IWeightReward>>();
            for (int rank = 1; rank <= RankExperienceRanges.Length; rank++)
            {
                string rankKey = string.Format("cat_reward_pool_rank_{0}", rank);
                IDictionary<string, object> rankNode = rewardsNode.TryGetNode(rankKey);
                Dictionary<string, IWeightReward> rankRewards = new Dictionary<string, IWeightReward>();
                foreach (string rewardKey in rankNode.Keys)
                {
                    IDictionary<string, object> rewardNode = rankNode.GetNode(rewardKey);
                    rankRewards.Add(rewardKey, new WeightReward(rewardNode));
                }
                RewardsByRank.Add(rank, rankRewards);
            }

            GenerationData = new Dictionary<string, CatGenerationData>();
            KittenRandom = descrNode.GetString("kitten_random", string.Empty);

            List<string> defaultPerksRandoms = new List<string>
            {
                descrNode.GetString("kitten_perks_random", string.Empty)
            };
            KittenPerksRandomsByRank = descrNode.GetStringList("kitten_perks_randoms", defaultPerksRandoms);
            KittenExperienceRandom = descrNode.GetString("kitten_experience_random", string.Empty);

            IDictionary<string, object> generationDataNode = descrNode.GetNode("generation_data");
            foreach (string key in generationDataNode.Keys)
            {
                IDictionary<string, object> genNode = generationDataNode.GetNode(key);
                GenerationData.Add(key, new CatGenerationData(genNode));
            }

            CatBreeds = new List<CatBreedDescription>();
            if (descrNode.ContainsKey("cat_breeds"))
            {
                foreach (IDictionary<string, object> breedNode in descrNode.GetNodeList("cat_breeds"))
                {
                    CatBreeds.Add(new CatBreedDescription(breedNode));
                }
            }

            CatColorIcons = new Dictionary<int, string>();
            foreach (IDictionary<string, object> colorNode in descrNode.GetNodeList("cats_color"))
            {
                int index = colorNode.GetInt("index", 0);
                string spriteId = colorNode.GetString("sprite_id", string.Empty);
                CatColorIcons.Add(index, spriteId);
            }

            FishGroups = new List<FishGroupInfoDescription>();
            foreach (IDictionary<string, object> fishGroupNode in descrNode.GetNodeList("cat_house_fish_groups"))
            {
                FishGroups.Add(new FishGroupInfoDescription(string.Empty, fishGroupNode));
            }

            IDictionary<string, object> growTimerNode = descrNode.TryGetNode("kitten_grow_timer");
            if (growTimerNode != null)
            {
                KittenGrowTimer = FactoryManager.Factory.Build<IAmount>(growTimerNode);
            }

            IDictionary<string, object> skipAdsNode = descrNode.TryGetNode("kitten_skip_by_ads_time_amount");
            if (skipAdsNode != null)
            {
                KittenSkipByAdsTimeAmount = FactoryManager.Factory.Build<IAmount>(skipAdsNode);
            }

            IDictionary<string, object> feedStacksNode = descrNode.TryGetNode("kitten_feed_stacks");
            if (feedStacksNode != null)
            {
                foreach (string key in feedStacksNode.Keys)
                {
                    object value = feedStacksNode.GetValue<object>(key, null);
                    KittenFeedStacks.Add(key, FactoryManager.Factory.Build<IAmount>(value));
                }
            }

            FeedKittenAutofillInventoriesGetter = BuildTypedDescription<IInventoriesGetter>(descrNode.TryGetNode("feed_kitten_autofill_inventories_getter"));
            AddCatReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("add_cat_reward"));
            CrossbreedReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("crossbreed_reward"));
            SendCatToWorkReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("send_cat_to_work_reward"));
            FeedKittenReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("feed_kitten_reward"));
            GrowKittenReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("grow_kitten_reward"));
        }

        // PORTED_RVA: 0x5e65844
        public CatBreedDescription GetBreed(int breedIndex)
        {
            if (breedIndex < 0 || breedIndex >= CatBreeds.Count)
            {
                return null;
            }
            return CatBreeds[breedIndex];
        }

        // PORTED_RVA: 0x5e658c8
        public string GetColorIconId(int colorIndex)
        {
            return CatColorIcons[colorIndex];
        }

        // PORTED_RVA: 0x5e65920
        public int GetDefaultCollarIndex(int breedIndex)
        {
            return GetBreed(breedIndex)?.DefaultCollarIndex ?? -1;
        }

        // PORTED_RVA: 0x5e65940
        public int CalculateRankFromExperience(int experience)
        {
            for (int i = RankExperienceRanges.Length - 1; i >= 0; i--)
            {
                if (RankExperienceRanges[i].Min <= experience)
                {
                    return i + 1;
                }
            }
            return 1;
        }

        // PORTED_RVA: 0x5e659a4
        public (int, int) CalculateRankBordersFromExperience(int experience)
        {
            for (int i = RankExperienceRanges.Length - 1; i >= 0; i--)
            {
                if (RankExperienceRanges[i].Min <= experience)
                {
                    return RankExperienceRanges[i];
                }
            }
            return (0, 0);
        }
    }
}
