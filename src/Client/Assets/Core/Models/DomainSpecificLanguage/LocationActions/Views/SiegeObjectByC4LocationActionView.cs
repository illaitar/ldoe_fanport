// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SiegeObjectByC4LocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Tool;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SiegeObjectByC4LocationActionView : LocationActionView<SiegeObjectByC4LocationAction, SimpleLocationActionViewDescription>
    {
        private CharacterController Character;

        // PORTED_RVA: 0x464c2a8
        public SiegeObjectByC4LocationActionView(GameManager manager, BattleController battleController, SiegeObjectByC4LocationAction action) : base(manager, battleController, action)
        {
            Character = battleController.Characters[action.Character];
            OnStart();
            action.OnDamaged += OnDamaged;
            action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x464c498
        private void OnStart()
        {
            Character.CharacterContainer.AnimatorController.Gather(Action.Tool.Description);
        }

        // PORTED_RVA: 0x464c574
        private void OnUpdate(double deltaTime)
        {
            Character.UpdateSpeed();
        }

        // PORTED_RVA: 0x464c58c
        private void OnDamaged(bool result, ITool tool)
        {
            if (result && Character.UseTargetChecker.CurrentTarget != null)
            {
                Character.UseTargetChecker.DestroyObject(Character.UseTargetChecker.CurrentTarget);
            }
            Character.CharacterContainer.AnimatorController.PlayToolSfx(true, string.Empty);
            if (tool.IsBroken)
            {
                Character.CharacterContainer.AnimatorController.BreakTool(BattleController.LocationController.LocationContainer.LocationTransform);
                Character.CharacterContainer.AnimatorController.SetTool(null);
            }
        }

        // PORTED_RVA: 0x464c6b4
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x464c6b8
        protected override void OnDispose()
        {
            Action.OnDamaged -= OnDamaged;
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
