// PORTED_CLASS: Client.Models.Schedule.DelegateRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Core.Models.Typed;

namespace Client.Models.Schedule
{
    internal sealed class DelegateRequirement : IRequirement, ITyped
    {
        private readonly Func<IEntity, IArguments, bool> _check;

        // PORTED_RVA: 0x4a2bb80
        public string Type { get; }

        // PORTED_RVA: 0x4a2bb3c
        public DelegateRequirement(string type, Func<IEntity, IArguments, bool> check)
        {
            Type = type;
            _check = check;
        }

        // PORTED_RVA: 0x4a2bb88
        public bool Check(IEntity entity, IArguments arguments = default)
        {
            return _check(entity, arguments);
        }
    }
}
