// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ElementalAttackPenetratesRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ElementalAttackPenetratesRequirement : Requirement
    {
        private readonly string[] _weaknesses;

        // PORTED_RVA: 0x475a2ec
        public ElementalAttackPenetratesRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _weaknesses = new string[] { descrNode.GetString("weakness", "") };
        }

        // PORTED_RVA: 0x475a3e8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity is CharacterModel character)
            {
                return character.ElementalAttack.CheckPenetration(_weaknesses);
            }
            return false;
        }

        // PORTED_RVA: 0x475a4dc
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(_weaknesses[0]))
            {
                logFunc(this, "weakness field is empty");
                return false;
            }
            return true;
        }
    }
}
