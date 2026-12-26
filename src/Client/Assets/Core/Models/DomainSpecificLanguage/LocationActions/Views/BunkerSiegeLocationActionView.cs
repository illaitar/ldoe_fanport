// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.BunkerSiegeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Triggers;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Tool;
using I2.Loc;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public sealed class BunkerSiegeLocationActionView : LocationActionView<BunkerSiegeLocationAction, SimpleLocationActionViewDescription>
    {
        private const string ToolWasBroken = "notify_tool_broken";
        private readonly CharacterController _character;
        private readonly BattleController _battleController;

        // PORTED_RVA: 0x45f1240
        public BunkerSiegeLocationActionView(GameManager manager, BattleController battleController, BunkerSiegeLocationAction action)
            : base(manager, battleController, action)
        {
            _battleController = battleController;
            _character = battleController.Characters[action.Character];
            OnStart();
            action.OnDamaged += OnDamaged;
            action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x45f1444
        private void OnStart()
        {
            if (Action.Tool != null)
            {
                _character.CharacterContainer.AnimatorController.Gather(Action.Tool.Description);
            }
        }

        // PORTED_RVA: 0x45f14cc
        private void OnUpdate(double deltaTime)
        {
            _character.UpdateSpeed();
        }

        // PORTED_RVA: 0x45f14e4
        private void OnDamaged(bool result, ITool tool)
        {
            if (tool.IsBroken)
            {
                BattleController.BattleUiController.FollowNotify(LocalizationManager.GetTermTranslation(ToolWasBroken), NotifyHudType.Bad, true);
                Manager.SoundManager.PlaySound("sounds_tools_break", _character.CharacterContainer.Transfrom);
            }

            if (result && _character.UseTargetChecker.CurrentTarget != null)
            {
                _character.UseTargetChecker.DestroyObject(_character.UseTargetChecker.CurrentTarget);
            }

            HackBunkerDoorTriggerController door = (HackBunkerDoorTriggerController)((BunkerBattleController)_battleController).Doors[Action.Target];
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
            _character.CharacterContainer.AnimatorController.PlayToolSfx(true, string.Empty);
            if (tool.IsBroken)
            {
                _character.CharacterContainer.AnimatorController.BreakTool(_battleController.LocationController.CachedTransform);
                _character.CharacterContainer.AnimatorController.SetTool(null);
            }
        }

        // PORTED_RVA: 0x45f1964
        protected override void OnActionComplete(ILocationAction action)
        {
            _character.CharacterContainer.AnimatorController.StopActionStance();
        }

        // PORTED_RVA: 0x45f1994
        protected override void OnDispose()
        {
            Action.OnDamaged -= OnDamaged;
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
