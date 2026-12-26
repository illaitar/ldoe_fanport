// PORTED_CLASS: Assets.Core.Manager.ModelViews.UseFreezingButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public class UseFreezingButtonModelState : CharacterUseButtonModelStateBase
    {
        private readonly HashSet<string> _lockedActivate;

        // PORTED_RVA: 0x58566d8
        public UseFreezingButtonModelState(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _lockedActivate = descrNode.GetHashSetString("locked_activate");
        }

        // PORTED_RVA: 0x5856758
        public override bool Check(BattleContext context, CharacterModel character)
        {
            string item = character.UseTarget.Item?.LocationObjectId ?? string.Empty;
            IState state = character.States["freezing"];
            if (!_lockedActivate.Contains(item))
            {
                return state.Activated;
            }
            return false;
        }
    }
}
