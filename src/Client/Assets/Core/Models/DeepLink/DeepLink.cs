// PORTED_CLASS: Assets.Core.Models.DeepLink.DeepLink
using System.Collections.Generic;
using Extensions;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DeepLink
{
    public abstract class DeepLink : Description.Description
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x5e1fcbc
        protected DeepLink(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
        }

        // PORTED_RVA: 0x5e20054
        public virtual bool Check(BattleContext context)
        {
            Arguments.Arguments arguments = GetArgumennts(context);
            return _requirement.Check(context.Player, arguments);
        }

        // PORTED_RVA: 0x5e1fe5c
        protected Arguments.Arguments GetArgumennts(BattleContext context)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("player", context.Player);
            arguments.AddEntity("location", context.LocationModel);
            arguments.AddEntity("character", context.Player.Character);
            return arguments;
        }

        public abstract void Invoke(BattleContext context);
    }
}
