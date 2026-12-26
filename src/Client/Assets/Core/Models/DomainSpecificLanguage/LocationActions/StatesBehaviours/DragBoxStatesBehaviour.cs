// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours.DragBoxStatesBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Entity;
using Assets.Core.Models.States;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours
{
    public sealed class DragBoxStatesBehaviour : StatesBehaviour
    {
        public override IAwaiter<bool> HasResponse
        {
            // PORTED_RVA: 0x45d2d70
            get;
        } = CompletedAwaiter.Of(false);

        public override bool IsActual
        {
            // PORTED_RVA: 0x45d2d78
            get => _states["drag_box"].Activated;
        }

        // PORTED_RVA: 0x45d0c7c
        public DragBoxStatesBehaviour(EntityContext context, IStates states, ConfigInfo config) : base(context, states, config)
        {
        }

        // PORTED_RVA: 0x45d2fd0
        protected override string[] CreateCapturedStates()
        {
            return new string[]
            {
                "cancel_action",
                "busy",
                "in_process",
            };
        }

        // PORTED_RVA: 0x45d30c0
        public override IAwaiter<Unit> Apply()
        {
            ApplyStates();
            return CompletedAwaiter.Default<Unit>();
        }
    }
}
