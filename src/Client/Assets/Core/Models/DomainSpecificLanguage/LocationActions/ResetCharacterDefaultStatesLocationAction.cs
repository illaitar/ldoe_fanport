// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ResetCharacterDefaultStatesLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ResetCharacterDefaultStatesLocationAction : LocationActionBase<ResetCharacterDefaultStatesLocationActionDescription>
    {
        private IStates _states;

        // PORTED_RVA: 0x4596be0
        public ResetCharacterDefaultStatesLocationAction(
            ResetCharacterDefaultStatesLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _states = owner.GetProperty<IStates>("states");
        }

        // PORTED_RVA: 0x4596d10
        protected override void OnInit()
        {
            foreach (KeyValuePair<string, bool> state in Description.States)
            {
                if (state.Value)
                {
                    _states.Activate(state.Key);
                }
                else
                {
                    _states.Deactivate(state.Key);
                }
            }
        }

        // PORTED_RVA: 0x45970e0
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45970e4
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45970e8
        protected override void Disposed()
        {
        }
    }
}
