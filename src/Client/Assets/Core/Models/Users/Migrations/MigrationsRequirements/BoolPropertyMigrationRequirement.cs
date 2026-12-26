// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.BoolPropertyMigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public class BoolPropertyMigrationRequirement : BasePathMigrationRequirement
    {
        // PORTED_RVA: 0x60483ec
        public BoolPropertyMigrationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x60483f0
        protected override bool Evaluate(object rawValue)
        {
            if (rawValue == null)
            {
                return false;
            }
            if (rawValue is bool b)
            {
                return b;
            }
            if (rawValue is int i)
            {
                return i != 0;
            }
            if (rawValue is long l)
            {
                return l != 0L;
            }
            if (rawValue is double d)
            {
                return d != 0.0;
            }
            if (rawValue is float f)
            {
                return f != 0.0f;
            }
            if (rawValue is string s)
            {
                return bool.TryParse(s, out bool parsed) && parsed;
            }
            return false;
        }
    }
}
