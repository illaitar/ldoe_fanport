// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SiegeObjectByToolLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Tool;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SiegeObjectByToolLocationActionView : LocationActionView<SiegeObjectByToolLocationAction, SimpleLocationActionViewDescription>
    {
        private const string ToolWasBroken = "notify_tool_broken";
        private CharacterController Character;

        // PORTED_RVA: 0x464c7d8
        public SiegeObjectByToolLocationActionView(GameManager manager, BattleController battleController, SiegeObjectByToolLocationAction action) : base(manager, battleController, action)
        {
            Character = battleController.Characters[action.Character];
            OnStart();
            action.OnDamaged += OnDamaged;
            action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x464c9c8
        private void OnStart()
        {
            Character.CharacterContainer.AnimatorController.Gather(Action.Tool.Description);
        }

        // PORTED_RVA: 0x464caa4
        private void OnUpdate(double deltaTime)
        {
            Character.UpdateSpeed();
        }

        // PORTED_RVA: 0x464cabc
        private void OnDamaged(bool result, ITool tool)
        {
            if (tool.IsBroken)
            {
                BattleController.BattleUiController.FollowNotify(LocalizationManager.GetTermTranslation(ToolWasBroken), NotifyHudType.Bad, true);
                Manager.SoundManager.PlaySound("sounds_tools_break", Character.CharacterContainer.Transfrom);
            }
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

        // PORTED_RVA: 0x464cd24
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x464cd28
        protected override void OnDispose()
        {
            Action.OnDamaged -= OnDamaged;
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
