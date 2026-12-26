// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours.FootStatesBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.States;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours
{
    public sealed class FootStatesBehaviour : StatesBehaviour
    {
        public override bool IsActual
        {
            // PORTED_RVA: 0x45d31b8
            get => !_states["drive"].Activated && !_states["drag_box"].Activated && !_states["zoom_out"].Activated;
        }

        // PORTED_RVA: 0x45d0d3c
        public FootStatesBehaviour(EntityContext context, IStates states, ConfigInfo config) : base(context, states, config)
        {
        }

        // PORTED_RVA: 0x45d34dc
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

        // PORTED_RVA: 0x45d3600
        public override async IAwaiter<Unit> Apply()
        {
            ApplyStates();
            await AsyncExtensions.WaitForDelay(TimeSpan.FromSeconds(Config.FootApplyDuration)).WithCancellationToken(_cancellationToken);
            return Unit.unit;
        }
    }
}
