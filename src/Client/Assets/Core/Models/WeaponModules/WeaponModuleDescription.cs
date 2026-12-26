// PORTED_CLASS: Assets.Core.Models.WeaponModules.WeaponModuleDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.WeaponModules
{
    public class WeaponModuleDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly IDictionary<string, float> _stats = new Dictionary<string, float>();

        public double Durability { get; private set; }
        public IRequirement Requirement { get; private set; }
        public double Cost { get; private set; }
        public ILabel PerkId { get; private set; }
        public HashSet<string> IncompatibleModules { get; }

        // PORTED_RVA: 0x5b76ed4
        public WeaponModuleDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Durability = descrNode.GetDouble("durability");
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            Cost = descrNode.GetDouble("cost");
            IncompatibleModules = descrNode.GetHashSetString("incompatible_modules");
            IDictionary<string, object> statsNode = descrNode.TryGetNode("stats");
            foreach (KeyValuePair<string, object> pair in statsNode)
            {
                _stats.Add(pair.Key, statsNode.GetFloat(pair.Key));
            }

            PerkId = BuildTypedDescription<ILabel>(descrNode.GetValue("perk_id", string.Empty));
        }

        // PORTED_RVA: 0x5b77478
        public string GetPerkId(IEntity entity, IArguments arguments = null)
        {
            return PerkId.GetLabel(entity, arguments);
        }

        // PORTED_RVA: 0x5b77530
        public float GetStat(string statId)
        {
            return _stats.TryGetValue(statId, out float value) ? value : 0f;
        }
    }
}
