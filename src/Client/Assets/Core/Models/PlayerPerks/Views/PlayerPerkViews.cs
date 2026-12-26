// PORTED_CLASS: Assets.Core.Models.PlayerPerks.Views.PlayerPerkViews
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.PlayerPerks.Views
{
    public class PlayerPerkViews : IDescription, IIdentified
    {
        // PORTED_RVA: 0x5c9a474
        public string Id { get; }

        // PORTED_RVA: 0x5c9a47c
        public Dictionary<string, PlayerPerkView> Perks { get; private set; }

        // PORTED_RVA: 0x5c9a48c
        public Dictionary<string, PlayerBuffView> Buffs { get; private set; }

        // PORTED_RVA: 0x5c9a49c
        public PlayerPerkViews(string id, IDictionary<string, object> node)
        {
            Id = id;
            IDictionary<string, object> colorsNode = node.GetNode("perk_colors");
            Dictionary<string, Color32> perkColors = new Dictionary<string, Color32>();
            foreach (KeyValuePair<string, object> pair in colorsNode)
            {
                perkColors[pair.Key] = colorsNode.GetColor32(pair.Key, default);
            }

            IDictionary<string, object> perksNode = node.GetNode("perks");
            Perks = new Descriptions<PlayerPerkView>();
            foreach (KeyValuePair<string, object> pair in perksNode)
            {
                Perks[pair.Key] = new PlayerPerkView(pair.Key, (IDictionary<string, object>)pair.Value, perkColors);
            }

            IDictionary<string, object> buffsNode = node.GetNode("buffs");
            Buffs = new Dictionary<string, PlayerBuffView>();
            foreach (KeyValuePair<string, object> pair in buffsNode)
            {
                Buffs[pair.Key] = new PlayerBuffView(buffsNode.GetNode(pair.Key));
            }
        }
    }
}
