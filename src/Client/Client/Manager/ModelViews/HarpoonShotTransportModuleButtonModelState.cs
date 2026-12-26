// PORTED_CLASS: Client.Manager.ModelViews.HarpoonShotTransportModuleButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Client.Manager.ModelViews
{
    internal class HarpoonShotTransportModuleButtonModelState : SwitchableTransportModuleButtonModelState
    {
        // PORTED_RVA: 0x4ea72ac
        public string State { get; }

        // PORTED_RVA: 0x4ea72b4
        public bool Activated { get; }

        // PORTED_RVA: 0x4ea72bc
        public HarpoonShotTransportModuleButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            State = descrNode.GetString("state", "");
            Activated = descrNode.GetBool("activated");
        }

        // PORTED_RVA: 0x4ea738c
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (!base.Check(context, character))
            {
                return false;
            }

            return character.States[State].Activated == Activated;
        }
    }
}
