// PORTED_CLASS: Client.Manager.ModelViews.SwitchableTransportModuleButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Client.Manager.ModelViews
{
    internal class SwitchableTransportModuleButtonModelState : BaseTransportModuleButtonModelState
    {
        // PORTED_RVA: 0x4ea91e8
        public string StackId { get; }

        // PORTED_RVA: 0x4ea91f0
        public int StateIndex { get; }

        // PORTED_RVA: 0x4ea70e0
        public SwitchableTransportModuleButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StackId = descrNode.GetString("stack_id", "");
            StateIndex = descrNode.GetInt("state_index");
        }

        // PORTED_RVA: 0x4ea7250
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (!base.Check(context, character))
            {
                return false;
            }

            return character.Transport.ModuleBox.ContainsId(StackId);
        }
    }
}
