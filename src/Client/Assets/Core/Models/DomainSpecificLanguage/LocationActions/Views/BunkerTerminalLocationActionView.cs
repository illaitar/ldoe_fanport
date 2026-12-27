// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.BunkerTerminalLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.LootObjects;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class BunkerTerminalLocationActionView : LocationActionView<BunkerTerminalLocationAction, SimpleLocationActionViewDescription>
    {
        private LootChestProgressBarController _progressBar;
        private CharacterController _characterController;
        private ISoundUnit _typingSound;

        // PORTED_RVA: 0x45f1cc0
        public BunkerTerminalLocationActionView(GameManager manager, BattleController battleController, BunkerTerminalLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnUpdate += OnUpdate;
            Action.OnSuccessUnlock += OnSuccessUnlock;
            _characterController = BattleController.Characters[Action.CharacterModel];
            _characterController.CharacterContainer.AnimatorController.UseTerminal();
            _progressBar = Manager.CacheManager.Take<LootChestProgressBarController>(CacheType.Object, "loot_progress_bar");
            _progressBar.Init(Manager.CacheManager, Manager.TsNow, BattleController.BattleUiController.MainCanvas, BattleController.BattleUiController.MainCamera);
            _progressBar.Show(new FollowTransformTarget(_characterController.CachedTransform, true), Action.Description.Duration, 1f, Vector3.up * 160f);
            _typingSound = Manager.SoundManager.PlaySound("sounds_other_keyboard_typing");
        }

        // PORTED_RVA: 0x45f20bc
        private void OnSuccessUnlock()
        {
            Manager.SoundManager.PlaySound("sounds_other_access_garanted");
        }

        // PORTED_RVA: 0x45f2118
        private void OnUpdate(double delta)
        {
            _characterController.UpdateSpeed();
        }

        // PORTED_RVA: 0x45f2130
        protected void ProgressBarDetach()
        {
            if (_progressBar != null && _progressBar.IsInited)
            {
                _progressBar.Dispose();
                _progressBar = null;
            }
        }

        // PORTED_RVA: 0x45f21d0
        private void StopSound()
        {
            _typingSound?.Stop();
        }

        // PORTED_RVA: 0x45f2278
        protected override void OnActionComplete(ILocationAction action)
        {
            StopSound();
            ProgressBarDetach();
            _characterController.CharacterContainer.AnimatorController.StopActionStance(false);
            Action.OnUpdate -= OnUpdate;
            Action.OnSuccessUnlock -= OnSuccessUnlock;
        }

        // PORTED_RVA: 0x45f23ac
        protected override void OnDispose()
        {
            StopSound();
            ProgressBarDetach();
        }
    }
}
