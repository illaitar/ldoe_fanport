// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.StateActiveChecker
using System.Collections.Generic;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class StateActiveChecker : LocationObjectCheckerBase
    {
        private readonly string _state;

        // PORTED_RVA: 0x6067aa4
        public StateActiveChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _state = descrNode.GetString("state", "");
        }

        // PORTED_RVA: 0x6067b40
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return GetState(owner).Activated;
        }

        // PORTED_RVA: 0x6067bf4
        protected IState GetState(ILocationObject locationObject)
        {
            return locationObject.GetProperty<States.States>("states")[_state];
        }
    }
}
