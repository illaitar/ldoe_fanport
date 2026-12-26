// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.StringPropertyMigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public class StringPropertyMigrationRequirement : BasePathMigrationRequirement
    {
        private readonly string _targetValue;
        private readonly string _operator;

        // PORTED_RVA: 0x604994c
        public StringPropertyMigrationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _targetValue = descrNode.GetString("value", "");
            _operator = descrNode.ContainsKey("operator") ? descrNode.GetString("operator", "") : "==";
        }

        // PORTED_RVA: 0x6049ab4
        protected override bool Evaluate(object rawValue)
        {
            string actualValue = rawValue?.ToString() ?? string.Empty;
            if (_operator == "!=")
            {
                return !actualValue.Equals(_targetValue);
            }
            return actualValue == _targetValue;
        }
    }
}
