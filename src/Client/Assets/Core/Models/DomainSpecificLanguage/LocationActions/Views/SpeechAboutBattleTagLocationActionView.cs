// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SpeechAboutBattleTagLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SpeechAboutBattleTagLocationActionView : SpeechLocationActionView
    {
        // PORTED_RVA: 0x464ea10
        public SpeechAboutBattleTagLocationActionView(GameManager manager, BattleController battleController, SpeechLocationAction action) : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x464ea84
        protected override void OnActionComplete(ILocationAction action)
        {
            string message = string.Format(
                LocalizationManager.GetTermTranslation(ViewDescription.Text),
                Manager.SyncContext.SyncGameManager.Models.UserModel.TagName);
            BattleController.BattleUiController.Container.SpeechController.ShowSpeech(
                BattleController.Characters[Action.CharacterModel].CharacterContainer.Transfrom,
                ViewDescription.NotifyType,
                ViewDescription.NotifyPriority,
                message,
                ViewDescription.Duration,
                ViewDescription.Offset,
                false);
        }
    }
}
