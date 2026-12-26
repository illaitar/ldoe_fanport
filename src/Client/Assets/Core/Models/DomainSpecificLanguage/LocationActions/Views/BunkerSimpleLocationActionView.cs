// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.BunkerSimpleLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Triggers;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class BunkerSimpleLocationActionView : LocationActionView<BunkerSimpleLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45f1ab4
        public BunkerSimpleLocationActionView(GameManager manager, BattleController battleController, BunkerSimpleLocationAction action)
            : base(manager, battleController, action)
        {
            SimpleBunkerTriggerController trigger = (SimpleBunkerTriggerController)((BunkerBattleController)battleController).Triggers[action.Target];
            if (trigger.Sfx != null)
            {
                trigger.Sfx.Play();
            }

            if (!string.IsNullOrEmpty(trigger.SoundEffect) && trigger.SoundSource != null)
            {
                Manager.SoundManager.PlaySound(trigger.SoundEffect, trigger.SoundSource, true);
            }
        }

        // PORTED_RVA: 0x45f1cbc
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
