// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SpeechLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SpeechLocationActionView : LocationActionView<SpeechLocationAction, SpeechLocationActionViewDescription>
    {
        // PORTED_RVA: 0x464ea14
        public SpeechLocationActionView(GameManager manager, BattleController battleController, SpeechLocationAction action) : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x464ed94
        protected override void OnActionComplete(ILocationAction action)
        {
            BattleController.BattleUiController.Container.SpeechController.ShowSpeech(
                BattleController.Characters[Action.CharacterModel].CharacterContainer.Transfrom,
                ViewDescription.NotifyType,
                ViewDescription.NotifyPriority,
                ViewDescription.Text,
                ViewDescription.Duration,
                ViewDescription.Offset);
        }
    }
}
