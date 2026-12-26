// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.WatchtowerSiegeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Game.Battle.Location.Triggers;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Tool;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class WatchtowerSiegeLocationActionView : LocationActionView<BunkerSiegeLocationAction, SimpleLocationActionViewDescription>
    {
        private const string ToolWasBroken = "notify_tool_broken";
        private CharacterController Character;

        // PORTED_RVA: 0x4663878
        public WatchtowerSiegeLocationActionView(GameManager manager, BattleController battleController, BunkerSiegeLocationAction action)
            : base(manager, battleController, action)
        {
            Character = battleController.Characters[Action.Character];
            OnStart();
            Action.OnDamaged += OnDamaged;
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x4663a68
        private void OnStart()
        {
            if (Action.Tool != null)
            {
                Character.CharacterContainer.AnimatorController.Gather(Action.Tool.Description);
            }
        }

        // PORTED_RVA: 0x4663af0
        private void OnUpdate(double deltaTime)
        {
            Character.UpdateSpeed();
        }

        // PORTED_RVA: 0x4663b08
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

            WatchtowerGateController gateController = BattleController.LocationController.ObjectsCollection.GetViewController<WatchtowerGateController>(Action.Target);
            HackDoorTriggerController door = gateController.GateController;
            door.IncHealth(-1);
            if (door.Container.Animator != null)
            {
                door.Container.Animator.SetTrigger("hit");
            }

            if (!result)
            {
                return;
            }

            door.Open();
            if (door.Container.Animator != null)
            {
                door.Container.Animator.SetTrigger("open");
            }

            door.Location.SetTrigger(door.Trigger, true);
            door.PlaySoundOpen();
            Character.CharacterContainer.AnimatorController.PlayToolSfx(true, string.Empty);

            if (tool.IsBroken)
            {
                Character.CharacterContainer.AnimatorController.BreakTool(BattleController.LocationController.LocationContainer.LocationTransform);
                Character.CharacterContainer.AnimatorController.StopActionStance(false);
                Character.CharacterContainer.AnimatorController.SetTool(null);
            }
        }

        // PORTED_RVA: 0x4663f38
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x4663f3c
        protected override void OnDispose()
        {
            Action.OnDamaged -= OnDamaged;
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
