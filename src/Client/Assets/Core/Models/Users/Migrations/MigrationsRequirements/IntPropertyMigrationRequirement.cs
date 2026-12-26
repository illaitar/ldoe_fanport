// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.IntPropertyMigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public class IntPropertyMigrationRequirement : BasePathMigrationRequirement
    {
        private readonly int _targetValue;
        private readonly string _operator;

        // PORTED_RVA: 0x6048978
        public IntPropertyMigrationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _targetValue = descrNode.GetInt("value", 0);
            _operator = descrNode.ContainsKey("operator") ? descrNode.GetString("operator", "") : "==";
        }

        // PORTED_RVA: 0x6048ad4
        protected override bool Evaluate(object rawValue)
        {
            if (rawValue == null)
            {
                return false;
            }
            int actualValue;
            if (rawValue is int i)
            {
                actualValue = i;
            }
            else if (rawValue is long l)
            {
                actualValue = (int)l;
            }
            else if (rawValue is short s16)
            {
                actualValue = s16;
            }
            else if (rawValue is byte b)
            {
                actualValue = b;
            }
            else if (rawValue is string s)
            {
                if (!int.TryParse(s, out actualValue))
                {
                    actualValue = ((IConvertible)s).ToInt32(null);
                }
            }
            else if (rawValue is IConvertible convertible)
            {
                actualValue = convertible.ToInt32(null);
            }
            else
            {
                return false;
            }

            if (_operator == "<")
            {
                return actualValue < _targetValue;
            }
            if (_operator == "<=")
            {
                return actualValue <= _targetValue;
            }
            if (_operator == ">")
            {
                return actualValue > _targetValue;
            }
            if (_operator == ">=")
            {
                return actualValue >= _targetValue;
            }
            if (_operator == "!=")
            {
                return actualValue != _targetValue;
            }
            return actualValue == _targetValue;
        }
    }
}
