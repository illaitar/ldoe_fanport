// PORTED_CLASS: Assets.Core.Models.Companions.CompanionStatTaskDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Validation;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionStatTaskDescription : ProducerTaskDescription
    {
        public const string TypeId = "companion_stat";
        public const string StatsContentType = "companion_stats";

        // PORTED_RVA: 0x45042dc
        public string Stat { get; }

        // PORTED_RVA: 0x45042e4
        public float Result => 0f;

        // PORTED_RVA: 0x45042ec
        public CompanionStatTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Stat = descrNode.GetString("stat", string.Empty);
        }

        // PORTED_RVA: 0x45043a0
        public override bool TryGetIsInstantForValidation(out bool isInstant)
        {
            isInstant = true;
            return true;
        }

        // PORTED_RVA: 0x45043b0
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrEmpty(Stat))
            {
                context.ErrorAt("companion-stat", "stat", "Не задан стат компаньона");
            }
        }
    }
}
