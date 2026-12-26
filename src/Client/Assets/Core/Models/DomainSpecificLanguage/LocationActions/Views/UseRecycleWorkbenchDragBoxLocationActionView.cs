// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseRecycleWorkbenchDragBoxLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseRecycleWorkbenchDragBoxLocationActionView : LocationActionView<UseRecycleWorkbenchDragBoxLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4662418
        public UseRecycleWorkbenchDragBoxLocationActionView(GameManager manager, BattleController battleController, UseRecycleWorkbenchDragBoxLocationAction action)
            : base(manager, battleController, action)
        {
            BattleController.Characters[Action.Character].CharacterContainer.AnimatorController.DropTheBox(2);
        }

        // PORTED_RVA: 0x4662550
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Manager.SoundManager != null)
            {
                Manager.SoundManager.PlaySound("sounds_other_chest_zombie_downfall");
            }
        }
    }
}
