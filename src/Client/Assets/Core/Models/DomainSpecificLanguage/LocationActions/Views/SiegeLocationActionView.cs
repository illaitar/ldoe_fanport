// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SiegeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Tool;
using Extensions;
using I2.Loc;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SiegeLocationActionView : LocationActionView<SiegeLocationAction, SimpleLocationActionViewDescription>
    {
        private const string ToolWasBroken = "notify_tool_broken";
        private CharacterController Character;

        // PORTED_RVA: 0x464b800
        public SiegeLocationActionView(GameManager manager, BattleController battleController, SiegeLocationAction action) : base(manager, battleController, action)
        {
            Character = battleController.Characters[action.Character];
            OnStart();
            action.OnDamaged += OnDamaged;
            action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x464b9f0
        private void OnStart()
        {
            if (Action.Tool == null)
            {
                Action.OnComplete -= OnActionComplete;
                OnDispose();
                return;
            }
            StructureView structureView = BattleController.BuilderController.GetBuildingStructureView(Action.Building);
            if (structureView.SiegeToolsSounds.TryGetValue(Action.Tool.Description.Id, out string sound))
            {
                Character.PlaySound(sound);
            }
            Character.CharacterContainer.AnimatorController.Gather(Action.Tool.Description, structureView.SiegeAnimationIndex);
            Vector3 direction = (BattleController.BuilderController.GetBuildingController(Action.Building, Action.Building.X, Action.Building.Y).Container.UseTransform.position - Character.Model.Position).normalized;
            Character.Model.SetRotation(direction.RotationVector(), true);
        }

        // PORTED_RVA: 0x464bde8
        private void OnUpdate(double deltaTime)
        {
            Character.UpdateSpeed();
        }

        // PORTED_RVA: 0x464be00
        private void OnDamaged(bool result, ITool tool)
        {
            if (tool.IsBroken && Action.Character.Id == "player")
            {
                BattleController.BattleUiController.FollowNotify(LocalizationManager.GetTermTranslation(ToolWasBroken), NotifyHudType.Bad, true);
                Manager.SoundManager.PlaySound("sounds_tools_break", Character.CharacterContainer.Transfrom);
            }
            Character.CharacterContainer.AnimatorController.PlayToolSfx(true, string.Empty);
            if (tool.IsBroken)
            {
                Character.CharacterContainer.AnimatorController.BreakTool(BattleController.LocationController.LocationContainer.LocationTransform);
                Character.CharacterContainer.AnimatorController.SetTool(null);
            }
        }

        // PORTED_RVA: 0x464c060
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Action.Tool == null)
            {
                return;
            }
            if (Action.IsCanceled)
            {
                Character.CharacterContainer.AnimatorController.StopToolWork();
                Character.CharacterContainer.AnimatorController.StopActionStance(true);
            }
            else if (Manager.References.ToolsView[Action.Tool.Description.Id].StopActionStanceOnComplete)
            {
                Character.CharacterContainer.AnimatorController.StopToolWork();
                Character.CharacterContainer.AnimatorController.SetActionStopTrigger();
            }
        }

        // PORTED_RVA: 0x464c188
        protected override void OnDispose()
        {
            Action.OnDamaged -= OnDamaged;
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
