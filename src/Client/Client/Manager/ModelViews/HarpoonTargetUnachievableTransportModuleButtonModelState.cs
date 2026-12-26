// PORTED_CLASS: Client.Manager.ModelViews.HarpoonTargetUnachievableTransportModuleButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Client.Game.Battle.Transport.DynamicParams;
using Extensions;

namespace Client.Manager.ModelViews
{
    internal class HarpoonTargetUnachievableTransportModuleButtonModelState : LockTransportModuleButtonModelState
    {
        // PORTED_RVA: 0x4ea74e8
        public string State { get; }

        // PORTED_RVA: 0x4ea74f0
        public HarpoonTargetUnachievableTransportModuleButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            State = descrNode.GetString("state", "");
        }

        // PORTED_RVA: 0x4ea77a0
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (!base.Check(context, character))
            {
                return false;
            }

            if (character.States[State].Activated)
            {
                return false;
            }

            return (character.Transport.DynamicParameters as AtvDynamicParameters).HarpoonCurrentTarget == null;
        }
    }
}
