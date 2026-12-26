// PORTED_CLASS: Client.Factory.RequirementFactory
using System;
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Client.Factory
{
    public class RequirementFactory : Assets.Core.Factory.Factory
    {
        // PORTED_RVA: 0x5350fd4
        public override object Build(params object[] arguments)
        {
            object first = arguments[0];
            if (first is bool || first is BoolValueCustom)
            {
                return Convert.ToBoolean(first)
                    ? (object)Requirement.ExpliticTrueRequirement
                    : Requirement.ExplicitFalseRequirement;
            }

            if (first is string || first is StringValueCustom)
            {
                return new ExternalRequirement(first.ToString());
            }

            IDictionary<string, object> node = first as IDictionary<string, object>;
            string type = node.GetString("type", string.Empty);
            return Build(type, arguments);
        }

        // PORTED_RVA: 0x5351200
        public RequirementFactory()
        {
        }
    }
}
