// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.MagicBoxLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Xmas;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class MagicBoxLocationActionView : LocationActionView<MagicBoxLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4632ef4
        public MagicBoxLocationActionView(GameManager manager, BattleController battleController, MagicBoxLocationAction action)
            : base(manager, battleController, action)
        {
            CharacterAnimatorController animatorController = battleController.Characters[action.Character].CharacterContainer.AnimatorController;
            animatorController.UseContainer();
        }

        // PORTED_RVA: 0x4633028
        protected override void OnActionComplete(ILocationAction action)
        {
            XmasMagicBoxContainer container = (XmasMagicBoxContainer)BattleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair((LocationObjectModel)Action.Target).Value.Container;
            container.Play(Action.PlaySfx);
        }
    }
}
