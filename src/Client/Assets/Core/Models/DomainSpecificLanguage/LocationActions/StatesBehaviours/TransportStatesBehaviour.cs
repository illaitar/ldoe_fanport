// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours.TransportStatesBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Entity;
using Assets.Core.Models.States;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours
{
    public sealed class TransportStatesBehaviour : StatesBehaviour
    {
        public override IAwaiter<bool> HasResponse
        {
            // PORTED_RVA: 0x45d523c
            get;
        } = CompletedAwaiter.Of(false);

        public override bool IsActual
        {
            // PORTED_RVA: 0x45d5244
            get => _states["drive"].Activated;
        }

        // PORTED_RVA: 0x45d0be0
        public TransportStatesBehaviour(EntityContext context, IStates states, ConfigInfo config) : base(context, states, config)
        {
        }

        // PORTED_RVA: 0x45d537c
        protected override string[] CreateCapturedStates()
        {
            return new string[]
            {
                "cancel_action",
                "stun",
                "in_process",
            };
        }

        // PORTED_RVA: 0x45d546c
        public override IAwaiter<Unit> Apply()
        {
            ApplyStates();
            return CompletedAwaiter.Default<Unit>();
        }
    }
}
