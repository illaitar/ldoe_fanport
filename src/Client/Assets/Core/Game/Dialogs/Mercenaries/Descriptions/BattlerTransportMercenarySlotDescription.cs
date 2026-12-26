// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.BattlerTransportMercenarySlotDescription
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Extensions;
using Models.Model.Battler.Description;
using Models.Model.Mercenaries;
using Models.Model.Mercenaries.Mercenary;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class BattlerTransportMercenarySlotDescription : Description
    {
        private List<string> _sortRulesId;
        private readonly Dictionary<string, Comparison<IMercenary>> _sortRules = new Dictionary<string, Comparison<IMercenary>>();

        public HashSet<string> Roles { get; }
        public int Priority { get; }
        public string Label { get; }
        public HashSet<Fraction> Fractions { get; }

        // PORTED_RVA: 0x4fc70f8
        public BattlerTransportMercenarySlotDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Roles = descrNode.GetHashSetString("roles");
            Priority = descrNode.GetInt("priority", 0);
            Label = descrNode.GetString("label", "");
            _sortRulesId = descrNode.GetStringList("sort_rules");

            List<string> fractionStrings = descrNode.GetStringList("fractions");
            Fractions = new HashSet<Fraction>();
            foreach (string fractionStr in fractionStrings)
            {
                if (Enum.TryParse(fractionStr, out Fraction fraction))
                {
                    Fractions.Add(fraction);
                }
            }

            _sortRules["min_gs"] = MinGs;
            _sortRules["max_gs"] = MaxGs;
        }

        // PORTED_RVA: 0x4fc755c
        public IMercenary GetSortedMercenary(IEnumerable<IMercenary> roledMercenaries)
        {
            if (!roledMercenaries.Any())
            {
                return null;
            }

            List<IMercenary> sorted = new List<IMercenary>(roledMercenaries);
            foreach (string ruleId in _sortRulesId)
            {
                sorted.Sort(_sortRules[ruleId]);
            }

            return sorted[0];
        }

        // PORTED_RVA: 0x4fc7784
        private int MaxGs(IMercenary mercenary1, IMercenary mercenary2)
        {
            float gs1 = GearScoreCalculator.CalculateGearScoreSingle(mercenary1);
            float gs2 = GearScoreCalculator.CalculateGearScoreSingle(mercenary2);
            if (gs1 > gs2)
            {
                return -1;
            }
            if (gs1 < gs2)
            {
                return 1;
            }
            return 0;
        }

        // PORTED_RVA: 0x4fc7810
        private int MinGs(IMercenary mercenary1, IMercenary mercenary2)
        {
            float gs1 = GearScoreCalculator.CalculateGearScoreSingle(mercenary1);
            float gs2 = GearScoreCalculator.CalculateGearScoreSingle(mercenary2);
            if (gs1 < gs2)
            {
                return -1;
            }
            if (gs1 > gs2)
            {
                return 1;
            }
            return 0;
        }
    }
}
