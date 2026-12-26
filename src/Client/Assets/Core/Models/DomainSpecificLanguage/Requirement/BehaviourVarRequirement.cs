// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BehaviourVarRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class BehaviourVarRequirement : Requirement
    {
        public bool IsEquals;

        // PORTED_RVA: 0x4750754
        public string Key { get; }

        // PORTED_RVA: 0x475075c
        public IAmount Value { get; }

        // PORTED_RVA: 0x4750764
        public BehaviourVarRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Key = descrNode.GetString("key", "");
            Value = Description.Description.BuildTypedDescription<IAmount>(descrNode.GetValue("value", 0));
            IsEquals = descrNode.GetBool("is_equals", false);
        }

        // PORTED_RVA: 0x4750934
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)entity;
            double varValue = character.GetVar(Key);
            if (IsEquals)
            {
                return Math.Abs(varValue - Value.Generate(entity)) < 0.1;
            }
            return varValue >= Value.Generate(entity);
        }
    }
}
