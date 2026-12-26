// PORTED_CLASS: Assets.Core.Models.CharacterImpacts.AmountCharacterImpactModifierDescription
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.CharacterImpacts
{
    public class AmountCharacterImpactModifierDescription : Description.Description, ICharacterImpactModifierDescription, IDescription, Identified.IIdentified
    {
        private readonly IAmount _amount;
        private readonly Func<double, double, double> _operation;
        private static readonly Dictionary<string, Func<double, double, double>> _operations;

        // PORTED_RVA: 0x5e5c624
        static AmountCharacterImpactModifierDescription()
        {
            _operations = new Descriptions<Func<double, double, double>>
            {
                { Consts.Add, (a, b) => a + b },
                { Consts.Multiply, (a, b) => a * b }
            };
        }

        // PORTED_RVA: 0x5e5c31c
        public AmountCharacterImpactModifierDescription(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("type", string.Empty), descrNode)
        {
            _amount = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("amount", 0) });
            string operation = descrNode.GetString("operation", string.Empty);
            _operation = _operations[operation];
        }

        // PORTED_RVA: 0x5e5c528
        protected virtual double GetModifier(IEntity entity, IArguments arguments = null)
        {
            return _amount.Generate(entity, arguments);
        }

        // PORTED_RVA: 0x5e5c5e0
        public double ApplyModifier(double amount, IEntity entity, IArguments arguments = null)
        {
            return _operation(amount, GetModifier(entity, arguments));
        }
    }
}
