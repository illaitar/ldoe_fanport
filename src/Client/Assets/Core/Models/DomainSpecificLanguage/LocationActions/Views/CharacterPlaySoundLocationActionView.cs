// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CharacterPlaySoundLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class CharacterPlaySoundLocationActionView : LocationActionView<CharacterPlaySoundLocationAction, CharacterPlaySoundLocationActionViewDescription>
    {
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x45f4ca4
        public CharacterPlaySoundLocationActionView(GameManager manager, BattleController battleController, CharacterPlaySoundLocationAction action)
            : base(manager, battleController, action)
        {
            _character = action.Owner.AvatarDescription.Id == "player" ? null : action.Owner;
        }

        // PORTED_RVA: 0x45f4d68
        protected override void OnActionComplete(ILocationAction action)
        {
            if (BattleController.Characters.ContainsKey(_character))
            {
                Manager.SoundManager.PlaySound(ViewDescription.Sound, BattleController.Characters[_character].CharacterContainer.Transfrom);
            }
        }
    }
}
