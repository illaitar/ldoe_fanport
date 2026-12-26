// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DefecateLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.LootObjects;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DefecateLocationActionView : LocationActionView<DefecateLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly CharacterController Character;
        private LootChestProgressBarController _progressBar;

        // PORTED_RVA: 0x45fd310
        public DefecateLocationActionView(GameManager manager, BattleController battleController, DefecateLocationAction action)
            : base(manager, battleController, action)
        {
            Character = battleController.Characters[action.Character];
            manager.SoundManager.PlaySound("sounds_character_pee");
            Character.CharacterContainer.AnimatorController.Piss();
            Character.CharacterContainer.UrinePixelate.Init(manager, battleController);
            Character.CharacterContainer.UrinePixelate.enabled = true;
            _progressBar = manager.CacheManager.Take<LootChestProgressBarController>(CacheType.Object, "loot_progress_bar");
            _progressBar.Init(manager.CacheManager, manager.TsNow, battleController.BattleUiController.MainCanvas, battleController.BattleUiController.Container.MainCamera);
            _progressBar.Show(new FollowTransformTarget(Character.CachedTransform, true), action.Duration, 1f, Vector3.up * 160f);
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x45fd6cc
        private void OnUpdate(double deltaTime)
        {
            Character.UpdateSpeed();
        }

        // PORTED_RVA: 0x45fd6e4
        protected override void OnActionComplete(ILocationAction action)
        {
            Action.OnUpdate -= OnUpdate;
            Character.CharacterContainer.AnimatorController.StopPiss();
            Character.CharacterContainer.AnimatorController.StopActionStance();
            Character.CharacterContainer.UrinePixelate.Dispose();
            Character.CharacterContainer.UrinePixelate.enabled = false;
            if (_progressBar != null && _progressBar.IsPlaing)
            {
                _progressBar.Dispose();
                _progressBar = null;
            }
        }

        // PORTED_RVA: 0x45fd888
        protected override void OnDispose()
        {
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
