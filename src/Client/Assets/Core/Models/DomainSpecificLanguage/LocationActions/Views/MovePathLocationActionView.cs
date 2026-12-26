// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.MovePathLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class MovePathLocationActionView : LocationActionView<MovePathLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x463484c
        public CharacterController Character { get; }

        // PORTED_RVA: 0x4634854
        public MovePathLocationActionView(GameManager manager, BattleController battleController, MovePathLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnUpdate += OnUpdate;
            Character = battleController.Characters[action.Character];
            Character.CharacterContainer.AnimatorController.SetTool(null, null, null, null);
            Character.UpdateCurrentWeapon();
        }

        // PORTED_RVA: 0x4634a30
        private void OnUpdate(double deltaTime)
        {
            if (Character.IsExistOnBattle)
            {
                Character.UpdateSpeed();
            }
        }

        // PORTED_RVA: 0x4634a6c
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Character.IsExistOnBattle)
            {
                Character.Model.ClearDpadSpeed();
                Character.UpdateSpeed();
            }
        }

        // PORTED_RVA: 0x4634ac0
        protected override void OnDispose()
        {
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
