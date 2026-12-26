// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DisassembleLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.LootObjects;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Any.NotifyHud;
using Core.Models.Typed;
using I2.Loc;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DisassembleLocationActionView : LocationActionView<DisassembleBuildingLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly BuilderStructureControllerBase _structureController;
        private readonly CharacterController _character;
        private LootChestProgressBarController _progressBar;

        // PORTED_RVA: 0x460057c
        public DisassembleLocationActionView(GameManager manager, BattleController battleController, DisassembleBuildingLocationAction action)
            : base(manager, battleController, action)
        {
            _structureController = battleController.BuilderController.GetBuildingController(action.Building, action.Building.X, action.Building.Y);
            _character = battleController.Characters[action.Character];
            OnStart();
            action.OnDisassemble += OnDisassemble;
            action.OnDisassembled += OnDisassembled;
        }

        // PORTED_RVA: 0x4600874
        private void OnStart()
        {
            _character.CharacterContainer.AnimatorController.UseContainer();
            _progressBar = Manager.CacheManager.Take<LootChestProgressBarController>(CacheType.Object, "loot_progress_bar");
            _progressBar.Init(Manager.CacheManager, Manager.TsNow, BattleController.BattleUiController.MainCanvas, BattleController.BattleUiController.MainCamera);
            _progressBar.Show(new FollowTransformTarget(_character.CachedTransform, true), Action.Description.Duration, 1f, Vector3.up * 160f);
            string sound = BattleController.BuilderController.GetBuildingStructureView(Action.Building).DisolveSound;
            Manager.SoundManager.PlaySound(sound);
        }

        // PORTED_RVA: 0x4600ab8
        private void OnDisassemble()
        {
            _structureController.DisassembleBuilding(BattleController);
        }

        // PORTED_RVA: 0x4600ad8
        private void OnDisassembled(IRewardResult rewardResult)
        {
            if (rewardResult == null || _character.Model != Manager.Player.Character)
            {
                return;
            }
            if (CheckIsEmpty(rewardResult))
            {
                BattleController.BattleUiController.FollowNotify(new Notify
                {
                    Text = LocalizationManager.GetTermTranslation("ui_notify_looted_nothing"),
                    HudType = NotifyHudType.Bad,
                    IconColor = Color.white
                });
                return;
            }
            ITyped typed = rewardResult;
            IGatheringActionViewNotify notify = FactoryManager.Factory.Build<IGatheringActionViewNotify>(
                typed.Type,
                new object[] { typed.Type, rewardResult, Manager.References, BattleController.BattleUiController });
            notify.Show();
        }

        // PORTED_RVA: 0x4600e6c
        private bool CheckIsEmpty(IRewardResult rewardResult)
        {
            if (rewardResult is CompositeRewardResult composite)
            {
                foreach (IRewardResult child in composite.RewardResults)
                {
                    if (!CheckIsEmpty(child))
                    {
                        return false;
                    }
                }
                return true;
            }
            return rewardResult is EmptyRewardResult;
        }

        // PORTED_RVA: 0x46011ac
        protected override void OnActionComplete(ILocationAction action)
        {
            _character.CharacterContainer.AnimatorController.StopActionStance();
        }

        // PORTED_RVA: 0x46011dc
        protected override void OnDispose()
        {
            Action.OnDisassemble -= OnDisassemble;
            Action.OnDisassembled -= OnDisassembled;
            if (_progressBar != null)
            {
                _progressBar.Dispose();
                _progressBar = null;
            }
            base.OnDispose();
        }
    }
}
