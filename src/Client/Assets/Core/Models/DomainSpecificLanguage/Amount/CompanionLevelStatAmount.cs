// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.CompanionLevelStatAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Companions;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class CompanionLevelStatAmount : Amount
    {
        public const string TypeId = "companion_level_stat";
        private readonly string _companion;
        private readonly string _stat;

        // PORTED_RVA: 0x47c760c
        public CompanionLevelStatAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _companion = descrNode.GetString("companion", string.Empty);
            _stat = descrNode.GetString("stat", string.Empty);
        }

        // PORTED_RVA: 0x47c7764
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            CompanionService companions = entity.Context.Player.Companions;
            if (companions.TryResolveId(_companion, GetCharacter(entity, arguments), out string id))
            {
                return companions.GetLevelStat(id, _stat);
            }
            return 0.0;
        }

        // PORTED_RVA: 0x47c787c
        private static IEntity GetCharacter(IEntity entity, IArguments arguments)
        {
            if (arguments != null && arguments.ContainsKey("character"))
            {
                IEntity character = arguments.GetEntity("character");
                if (character != null)
                {
                    return character;
                }
            }
            return entity;
        }
    }
}
