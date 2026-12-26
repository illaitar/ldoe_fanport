// PORTED_CLASS: Client.Models.Schedule.DelegateAmount
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Core.Models.Typed;

namespace Client.Models.Schedule
{
    internal sealed class DelegateAmount : IAmount, ITyped
    {
        private readonly Func<IEntity, IArguments, double> _generate;

        // PORTED_RVA: 0x4a2bb14
        public string Type { get; }

        // PORTED_RVA: 0x4a2bad0
        public DelegateAmount(string type, Func<IEntity, IArguments, double> generate)
        {
            Type = type;
            _generate = generate;
        }

        // PORTED_RVA: 0x4a2bb1c
        public double Generate(IEntity entity, IArguments arguments = default)
        {
            return _generate(entity, arguments);
        }
    }
}
