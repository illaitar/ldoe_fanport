// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CutsceneLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public sealed class CutsceneLocationActionView : LocationActionView<CutsceneLocationAction, CutsceneLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45fbb54
        public CutsceneLocationActionView(GameManager manager, BattleController battleController, CutsceneLocationAction action)
            : base(manager, battleController, action)
        {
            Action.CutsceneActivationChanged += OnCutsceneActivationChanged;
        }

        // PORTED_RVA: 0x45fbc2c
        private void OnCutsceneActivationChanged((bool isCutsceneActive, bool isResponseAvailable) state)
        {
            if (!state.isResponseAvailable)
            {
                return;
            }

            if (state.isCutsceneActive)
            {
                ViewDescription.Response.Do(Action.TargetCharacter);
            }
            else
            {
                ViewDescription.Response.Undo(Action.TargetCharacter);
            }
        }

        // PORTED_RVA: 0x45fbd74
        protected override void OnActionComplete(ILocationAction action)
        {
            Action.CutsceneActivationChanged -= OnCutsceneActivationChanged;
        }
    }
}
