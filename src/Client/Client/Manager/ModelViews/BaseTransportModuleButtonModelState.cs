// PORTED_CLASS: Client.Manager.ModelViews.BaseTransportModuleButtonModelState
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Client.Manager.ModelViews
{
    public abstract class BaseTransportModuleButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x4ea72a4
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x4ea6c94
        protected BaseTransportModuleButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Requirement = FactoryManager.Factory.Build<IRequirement>(descrNode.TryGetNode("requirement"));
        }

        // PORTED_RVA: 0x4ea6e34
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (character.Transport == null)
            {
                return false;
            }

            if (!character.Transport.ModuleBox.ContainsTag("active_module"))
            {
                return false;
            }

            return Requirement.Check(character, character.Context.Arguments);
        }
    }
}
