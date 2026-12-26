// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours.GetOffTransportStatesBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.States;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours
{
    public sealed class GetOffTransportStatesBehaviour : StatesBehaviour
    {
        public override bool IsActual
        {
            // PORTED_RVA: 0x45d3b10
            get => _states["get_off_transport"].Activated || HasCapturedStates;
        }

        // PORTED_RVA: 0x45d0bbc
        public GetOffTransportStatesBehaviour(EntityContext context, IStates states, ConfigInfo config) : base(context, states, config)
        {
        }

        // PORTED_RVA: 0x45d3c6c
        protected override string[] CreateCapturedStates()
        {
            return new string[]
            {
                "stun",
                "cancel_action",
                "busy",
                "in_process",
            };
        }

        // PORTED_RVA: 0x45d3d90
        public override async IAwaiter<Unit> Apply()
        {
            if ((await AsyncExtensions.WaitForConditionAsync(() => !_states["get_off_transport"].Activated).WithCancellationToken(_cancellationToken)).IsRight)
            {
                ApplyStates();
            }

            return Unit.unit;
        }
    }
}
