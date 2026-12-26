// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.TakeDragBoxLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class TakeDragBoxLocationActionView : LocationActionView<ICharacterLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4654628
        public TakeDragBoxLocationActionView(GameManager manager, BattleController battleController, ICharacterLocationAction action)
            : base(manager, battleController, action)
        {
            BattleController.Characters[Action.Character].CharacterContainer.AnimatorController.TakeTheBox(0);
        }

        // PORTED_RVA: 0x46547c4
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Manager.SoundManager != null)
            {
                Manager.SoundManager.PlaySound("sounds_other_take_loot");
            }
        }
    }
}
