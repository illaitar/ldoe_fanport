// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours.ZoomOutFootStatesBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.States;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours
{
    public sealed class ZoomOutFootStatesBehaviour : StatesBehaviour
    {
        public override bool IsActual
        {
            // PORTED_RVA: 0x45d550c
            get => true;
        }

        // PORTED_RVA: 0x45d0d18
        public ZoomOutFootStatesBehaviour(EntityContext context, IStates states, ConfigInfo config) : base(context, states, config)
        {
        }

        // PORTED_RVA: 0x45d5514
        protected override string[] CreateCapturedStates()
        {
            return new string[]
            {
                "disable_actions",
                "cancel_action",
                "stun",
                "busy",
                "in_process",
            };
        }

        // PORTED_RVA: 0x45d566c
        public override async IAwaiter<Unit> Apply()
        {
            if ((await AsyncExtensions.WaitForDelay(TimeSpan.FromSeconds(Config.ZoomOutApplyDelay)).WithCancellationToken(_cancellationToken)).IsRight)
            {
                ApplyStates();
            }

            return Unit.unit;
        }
    }
}
