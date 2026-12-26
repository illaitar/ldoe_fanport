// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SpawnCircleTraceWithSafeZoneLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SpawnCircleTraceWithSafeZoneLocationActionView : LocationActionView<SpawnCircleTraceWithSafeZoneLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x464dae4
        public SpawnCircleTraceWithSafeZoneLocationActionView(GameManager manager, BattleController battleController, SpawnCircleTraceWithSafeZoneLocationAction action) : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x464db54
        protected override void OnInit()
        {
            Action.DrawCircle += OnDrawCircle;
        }

        // PORTED_RVA: 0x464dbe4
        protected override void OnDispose()
        {
            Action.DrawCircle -= OnDrawCircle;
        }

        // PORTED_RVA: 0x464dc74
        private void OnDrawCircle(double radius)
        {
            DrawInfectedCircle(radius);
            DrawSafeZone();
        }

        // PORTED_RVA: 0x464dc8c
        private void DrawInfectedCircle(double radius)
        {
            BattleController.LocationController.RoadsController.DrawBrush(
                Action.Center,
                (float)radius,
                Action.BrushStrength,
                Action.ColorMask,
                Action.TraceIntId,
                false,
                -1.0,
                Action.Description.IsCustomTextureTrace,
                Action.Description.TextureTraceIntId);
        }

        // PORTED_RVA: 0x464de00
        private void DrawSafeZone()
        {
            BattleController.LocationController.RoadsController.ClearBrush(
                Action.SafeZoneCenter,
                (float)Action.SafeZoneRadius,
                Action.Description.SafeZoneChannelMask,
                Action.Description.IsCustomSafeZoneTextureTrace,
                Action.Description.SafeZoneTextureTraceIntId);
        }

        // PORTED_RVA: 0x464df20
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
