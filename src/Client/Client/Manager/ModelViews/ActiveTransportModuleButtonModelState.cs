// PORTED_CLASS: Client.Manager.ModelViews.ActiveTransportModuleButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Client.Manager.ModelViews
{
    public class ActiveTransportModuleButtonModelState : BaseTransportModuleButtonModelState
    {
        // PORTED_RVA: 0x4ea6c10
        public HashSet<string> AvailableStacks { get; }

        // PORTED_RVA: 0x4ea6c18
        public ActiveTransportModuleButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AvailableStacks = descrNode.GetHashSetString("available_stacks");
        }

        // PORTED_RVA: 0x4ea6de0
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (!base.Check(context, character))
            {
                return false;
            }

            foreach (string availableStack in AvailableStacks)
            {
                if (character.Transport.ModuleBox.ContainsId(availableStack))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
