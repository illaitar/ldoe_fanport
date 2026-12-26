// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.GatheringLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.NotifyHud;
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Tool;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObject.View;
using Core.Models.Typed;
using I2.Loc;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class GatheringLocationActionView : LocationActionView<GatheringLocationAction, SimpleLocationActionViewDescription>
    {
        private const string ToolWasBroken = "notify_tool_broken";
        private readonly CharacterController _character;
        private readonly CharacterAnimatorController _animatorController;
        private readonly LocationObjectViewDescription _locationObjectViewDescription;

        // PORTED_RVA: 0x4609b7c
        public GatheringLocationActionView(GameManager manager, BattleController battleController, GatheringLocationAction action)
            : base(manager, battleController, action)
        {
            _character = battleController.Characters[action.Character];
            _animatorController = _character.CharacterContainer.AnimatorController;
            _locationObjectViewDescription = manager.References.LocationObjectsViews[((ILocationObject)action.GatheredObject).LocationObjectId];
            OnStart();
        }

        // PORTED_RVA: 0x4609d94
        private void OnStart()
        {
            OnSetTool();
            Action.OnGathered += OnGathered;
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x4609e9c
        private void OnSetTool()
        {
            if (Action.Tool == null)
            {
                return;
            }
            _character.CharacterContainer.AnimatorController.Gather(Action.Tool.Description, 0, _character, Action.Tool.Stack);
        }

        // PORTED_RVA: 0x460a004
        private void OnUpdate(double deltaTime)
        {
            _character.UpdateSpeed();
        }

        // PORTED_RVA: 0x460a01c
        private void OnGathered(IRewardResult rewardResult, ITool tool)
        {
            if (tool.IsBroken)
            {
                if (Action.IsPlayer)
                {
                    BattleController.BattleUiController.FollowNotify(LocalizationManager.GetTermTranslation(ToolWasBroken), NotifyHudType.Bad, true);
                }
                Manager.SoundManager.PlaySound("sounds_tools_break", _character.CharacterContainer.Transfrom);
            }
            if (rewardResult != null && !(rewardResult is EmptyRewardResult) && Action.IsPlayer)
            {
                ITyped typed = rewardResult;
                IGatheringActionViewNotify notify = FactoryManager.Factory.Build<IGatheringActionViewNotify>(
                    typed.Type,
                    new object[] { typed.Type, rewardResult, Manager.References, BattleController.BattleUiController });
                notify.Show();
            }
            _character.CharacterContainer.AnimatorController.PlayToolSfx(_locationObjectViewDescription.UseDefaultGatheringSfx, _locationObjectViewDescription.OverwriteGatheringSfxId);
            if (tool.IsBroken)
            {
                _character.CharacterContainer.AnimatorController.BreakTool(BattleController.LocationController.LocationContainer.LocationTransform);
                _character.CharacterContainer.AnimatorController.SetTool(null);
            }
        }

        // PORTED_RVA: 0x460a4e4
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Action.Tool == null)
            {
                return;
            }
            ToolViewDescription toolView = Manager.References.ToolsView[Action.Tool.Description.Id];
            if (!Action.Character.CheckTool(Action.GatheredObject))
            {
                ResetTool();
                return;
            }
            if (!toolView.SetTool)
            {
                _character.UpdateCurrentWeapon(false, true, false);
            }
        }

        // PORTED_RVA: 0x460a63c
        private void ResetTool()
        {
            _animatorController.SetTool(null);
            _character.UpdateCurrentWeapon(false, true, false);
        }

        // PORTED_RVA: 0x460a688
        protected override void OnDispose()
        {
            Action.OnGathered -= OnGathered;
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
