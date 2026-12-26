// PORTED_CLASS: Assets.Core.Models.PlayerPerks.PlayerPerkDescriptions
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.PlayerPerks
{
    public class PlayerPerkDescriptions : IDescription, IIdentified
    {
        // PORTED_RVA: 0x5c959a0
        public string Id { get; }

        // PORTED_RVA: 0x5c959a8
        public string PerkRandomId { get; }

        // PORTED_RVA: 0x5c959b0
        public string PointsAmountId { get; }

        // PORTED_RVA: 0x5c959b8
        public string GetPerkActionId { get; }

        // PORTED_RVA: 0x5c959c0
        public string RefreshSyncPriceId { get; }

        // PORTED_RVA: 0x5c959c8
        public string RefreshSyncPriceActionId { get; }

        // PORTED_RVA: 0x5c959d0
        public string RefreshPerksByAdsActionId { get; }

        // PORTED_RVA: 0x5c959d8
        public string ClaimedPerkPointsResourceId { get; }

        // PORTED_RVA: 0x5c959e0
        public Dictionary<string, PlayerPerkGroup> Groups { get; }

        // PORTED_RVA: 0x5c959e8
        public Descriptions<PlayerPerkDescription> Perks { get; }

        // PORTED_RVA: 0x5c959f0
        public PlayerPerkDescriptions(string id, IDictionary<string, object> node)
        {
            Id = id;
            PerkRandomId = node.GetString("perk_random_id", string.Empty);
            PointsAmountId = node.GetString("points_amount_id", string.Empty);
            GetPerkActionId = node.GetString("get_perk_action_id", string.Empty);
            RefreshSyncPriceId = node.GetString("refresh_sync_price", string.Empty);
            RefreshSyncPriceActionId = node.GetString("refresh_sync_price_action_id", string.Empty);
            RefreshPerksByAdsActionId = node.GetString("refresh_perks_by_ads_action_id", string.Empty);
            ClaimedPerkPointsResourceId = node.GetString("claimed_perk_points_resource_id", string.Empty);

            IDictionary<string, object> groupsNode = node.GetNode("groups");
            Groups = new Descriptions<PlayerPerkGroup>();
            foreach (KeyValuePair<string, object> pair in groupsNode)
            {
                Groups[pair.Key] = new PlayerPerkGroup(pair.Key, (IDictionary<string, object>)pair.Value);
            }

            IDictionary<string, object> perksNode = node.GetNode("perks");
            Perks = new Descriptions<PlayerPerkDescription>();
            foreach (KeyValuePair<string, object> pair in perksNode)
            {
                IDictionary<string, object> perkNode = (IDictionary<string, object>)pair.Value;
                Perks[pair.Key] = Description.Description.BuildTypedDescription<PlayerPerkDescription>(pair.Key, perkNode);
            }
        }
    }
}
