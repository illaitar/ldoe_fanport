// PORTED_CLASS: Assets.Core.Game.Start.Tips
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Start
{
    public class Tips
    {
        private Dictionary<string, Tip> _tips = new Dictionary<string, Tip>();
        private Dictionary<string, List<string>> _categoryTipes = new Dictionary<string, List<string>>();

        // PORTED_RVA: 0x4819190
        public Tips(IDictionary<string, object> data)
        {
            IDictionary<string, object> tipsNode = data.GetNode("tips");
            foreach (KeyValuePair<string, object> entry in tipsNode)
            {
                _tips[entry.Key] = new Tip(entry.Key, tipsNode.GetNode(entry.Key));
            }

            IDictionary<string, object> categoryNode = data.GetNode("category");
            foreach (string key in categoryNode.Keys)
            {
                _categoryTipes[key] = categoryNode.GetStringList(key);
            }
        }

        // PORTED_RVA: 0x4818c20
        public Tip GetRandomTip(string category, IEntity entity, Arguments args)
        {
            List<string> ids = _categoryTipes[category];
            List<Tip> validTips = new List<Tip>();
            foreach (string id in ids)
            {
                Tip tip = _tips[id];
                if (tip.Requirement.Check(entity, args))
                {
                    validTips.Add(tip);
                }
            }

            if (validTips.Count == 0)
            {
                return _tips[ids[Random.Range(0, ids.Count)]];
            }

            return validTips[Random.Range(0, validTips.Count)];
        }
    }
}
