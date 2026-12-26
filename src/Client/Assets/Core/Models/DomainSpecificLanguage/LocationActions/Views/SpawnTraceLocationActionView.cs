// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SpawnTraceLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SpawnTraceLocationActionView : LocationActionView<ISpawnTraceLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x464e4f0
        public SpawnTraceLocationActionView(GameManager manager, BattleController battleController, ISpawnTraceLocationAction action) : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x464e560
        protected override void OnInit()
        {
            Action.DrawTrace += OnDrawTrace;
        }

        // PORTED_RVA: 0x464e650
        protected override void OnDispose()
        {
            Action.DrawTrace -= OnDrawTrace;
        }

        // PORTED_RVA: 0x464e744
        private void OnDrawTrace(Vector3 position, double radius, double remainingLifeTime)
        {
            BattleController.LocationController.RoadsController.DrawBrush(
                position,
                (float)radius,
                Action.BrushStrength,
                Action.ColorMask,
                Action.TraceIntId,
                Action.IsDestructible,
                remainingLifeTime);
        }

        // PORTED_RVA: 0x464ea0c
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
