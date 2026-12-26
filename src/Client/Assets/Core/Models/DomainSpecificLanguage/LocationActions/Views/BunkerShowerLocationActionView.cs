// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.BunkerShowerLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location;
using Assets.Core.Game.Battle.LootObjects;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class BunkerShowerLocationActionView : LocationActionView<CleanlinessLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly BunkerShowerController _controller;
        private readonly CharacterController _character;
        private LootChestProgressBarController _progressBar;

        // PORTED_RVA: 0x45f0ac4
        public BunkerShowerLocationActionView(GameManager manager, BattleController battleController, CleanlinessLocationAction action)
            : base(manager, battleController, action)
        {
            _character = battleController.Characters[action.Character];
            _controller = (BunkerShowerController)((BunkerBattleController)battleController).Triggers[action.Target];
            manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (action.Started)
            {
                OnStartClean();
            }
            action.StartClean += OnStartClean;
            action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x45f1040
        private void OnUpdate(double deltaTime)
        {
            _character.UpdateSpeed();
        }

        // PORTED_RVA: 0x45f0e00
        private void OnStartClean()
        {
            _controller.StartFx();
            Manager.SoundManager.PlaySound("sounds_character_take_a_shower");
            BattleController.PlayerBodyPartsController.UndressForShower();
            _character.CharacterContainer.AnimatorController.TakeShower();
            _progressBar = Manager.CacheManager.Take<LootChestProgressBarController>(CacheType.Object, "loot_progress_bar");
            _progressBar.Init(Manager.CacheManager, Manager.TsNow, BattleController.BattleUiController.MainCanvas, BattleController.BattleUiController.Container.MainCamera);
            _progressBar.Show(new FollowTransformTarget(_character.CachedTransform, true), Action.Duration, 1f, Vector3.up * 160f);
        }

        // PORTED_RVA: 0x45f1058
        protected override void OnActionComplete(ILocationAction action)
        {
            _controller.StopFx();
            _character.ModelView.OnUpdateBodyParts();
            _character.CharacterContainer.AnimatorController.StopActionStance();
        }

        // PORTED_RVA: 0x45f10b4
        protected override void OnDispose()
        {
            Action.StartClean -= OnStartClean;
            Action.OnUpdate -= OnUpdate;
            if (_progressBar != null && _progressBar.IsPlaing)
            {
                _progressBar.Dispose();
                _progressBar = null;
            }
            base.OnDispose();
        }
    }
}
