// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.FloatPropertyMigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public class FloatPropertyMigrationRequirement : BasePathMigrationRequirement
    {
        private readonly float _targetValue;
        private readonly string _operator;
        private const float _epsilon = 0.0001f;

        // PORTED_RVA: 0x60484fc
        public FloatPropertyMigrationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _targetValue = descrNode.GetFloat("value", 0f);
            _operator = descrNode.ContainsKey("operator") ? descrNode.GetString("operator", "") : "==";
        }

        // PORTED_RVA: 0x6048658
        protected override bool Evaluate(object rawValue)
        {
            if (rawValue == null)
            {
                return false;
            }
            float actualValue;
            if (rawValue is float f)
            {
                actualValue = f;
            }
            else if (rawValue is double d)
            {
                actualValue = (float)d;
            }
            else if (rawValue is int i)
            {
                actualValue = i;
            }
            else if (rawValue is long l)
            {
                actualValue = l;
            }
            else if (rawValue is string s)
            {
                if (!float.TryParse(s, out actualValue))
                {
                    actualValue = ((IConvertible)s).ToSingle(null);
                }
            }
            else if (rawValue is IConvertible convertible)
            {
                actualValue = convertible.ToSingle(null);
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
                return Math.Abs(actualValue - _targetValue) >= _epsilon;
            }
            return Math.Abs(actualValue - _targetValue) < _epsilon;
        }
    }
}
