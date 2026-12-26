// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.StartFishingLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.HpHud;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Minigames;
using I2.Loc;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class StartFishingLocationActionView : LocationActionView<StartFishingLocationAction, StartFishingLocationActionViewDescription>
    {
        private CharacterController _characterController;
        private CharacterAnimatorController _characterAnimator;
        private string _toolKey;
        private float _x;
        private float _y;
        private IFishingProgress _fishingProgress;
        private float _xTarget;
        private float _score;
        private ISoundUnit _rodReelSound;
        private bool _started;
        private UiHpHudManager _hudsManager;
        private FishingDialogModelView _fishingDialogModelView;
        private bool _fishingStopped;
        private ISoundUnit _sound;

        // PORTED_RVA: 0x4650774
        public StartFishingLocationActionView(GameManager manager, BattleController battleController, StartFishingLocationAction action) : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x46507e4
        protected override void OnInit()
        {
            base.OnInit();
            _fishingDialogModelView = Manager.ModelView.FishingDialogModelView;
            _characterController = BattleController.Characters[Action.OwnerCharacter];
            _characterAnimator = _characterController.CharacterContainer.AnimatorController;
            _toolKey = Action.CurrentFishingRodCell.Stack.GetDescription().Id;
            _fishingProgress = (IFishingProgress)Action.Minigame;
            _characterAnimator.StartFishing(_toolKey, GetProgress());
            Manager.SoundManager.PlaySound("sounds_fishing_line");
            _xTarget = Random.Range(-1f, 1f);
            _hudsManager = new UiHpHudManager(Manager);
            Attach();
        }

        // PORTED_RVA: 0x4650d18
        private void Attach()
        {
            Action.OnMinigameComplete += OnScoreEarned;
            Action.OnUpdate += OnUpdate;
            Action.OnStartMiniGame += OnStartMinigame;
            Action.Nibbling += OnNibbling;
            Action.MissNibbling += OnMissNibbling;
            _fishingDialogModelView.OnPushRod += OnPushRod;
            _fishingDialogModelView.OnReleaseRod += OnReleaseRod;
        }

        // PORTED_RVA: 0x4650fb0
        private void Detach()
        {
            Action.OnMinigameComplete -= OnScoreEarned;
            Action.OnUpdate -= OnUpdate;
            Action.OnStartMiniGame -= OnStartMinigame;
            Action.Nibbling -= OnNibbling;
            Action.MissNibbling -= OnMissNibbling;
            _fishingDialogModelView.OnPushRod -= OnPushRod;
            _fishingDialogModelView.OnReleaseRod -= OnReleaseRod;
        }

        // PORTED_RVA: 0x4651248
        private void OnNibbling(bool value)
        {
            StopNibblingSound();
            if (value)
            {
                PlayNibblingSound();
                _characterAnimator.StartNibbling();
                return;
            }
            _characterAnimator.StopNibbling();
        }

        // PORTED_RVA: 0x4651354
        private void PlayNibblingSound()
        {
            _sound = Manager.SoundManager.PlaySound("sounds_fishing_bell");
        }

        // PORTED_RVA: 0x465129c
        private void StopNibblingSound()
        {
            if (_sound != null)
            {
                _sound.Stop();
                _sound = null;
            }
        }

        // PORTED_RVA: 0x46513c0
        private void OnMissNibbling()
        {
            _characterAnimator.MissNibbling();
        }

        // PORTED_RVA: 0x46513d8
        private void OnStartMinigame()
        {
            _characterAnimator.StartMiniGame();
            _started = true;
            StartRodReelSound();
        }

        // PORTED_RVA: 0x4651490
        private void OnReleaseRod()
        {
            StopRodReelSound();
        }

        // PORTED_RVA: 0x4651494
        private void StopRodReelSound()
        {
            if (_rodReelSound != null && _started)
            {
                _rodReelSound.Stop(0.4f);
            }
        }

        // PORTED_RVA: 0x4651550
        private void OnPushRod()
        {
            if (_started)
            {
                StartRodReelSound();
            }
        }

        // PORTED_RVA: 0x4651408
        private void StartRodReelSound()
        {
            _rodReelSound = Manager.SoundManager.PlaySound("sounds_fishing_fishing_rod_reel", _characterController.CharacterContainer.Transfrom);
        }

        // PORTED_RVA: 0x4651560
        private void OnUpdate(double deltaTime)
        {
            if (!Action.Minigame.Inited)
            {
                return;
            }
            float targetY = _fishingProgress.FishDamaged ? 1f : -1f;
            float t = (float)deltaTime;
            _x = Mathf.Lerp(_x, _xTarget, t);
            _y = Mathf.Lerp(_y, targetY, t);
            if (Mathf.Abs(_x - _xTarget) <= 0.1f)
            {
                _xTarget = Random.Range(-1f, 1f);
            }
            _characterAnimator.SetFishingState(_x, _y, GetProgress());
        }

        // PORTED_RVA: 0x4650b7c
        private float GetProgress()
        {
            if (_fishingProgress.FishHealthMax <= 0)
            {
                return 0.25f;
            }
            return 1f - (float)_fishingProgress.CurrentFishHealth / _fishingProgress.FishHealthMax;
        }

        // PORTED_RVA: 0x4651758
        private void OnScoreEarned(float score)
        {
            StopRodReelSound();
            _started = false;
            _score = score;
            if (score <= 0f)
            {
                BattleController.BattleUiController.FollowNotify(LocalizationManager.GetTermTranslation(ViewDescription.FishEscapeTerm), NotifyHudType.Bad);
                Manager.SoundManager.PlaySound("sounds_fishing_loose", _characterController.CharacterContainer.Transfrom);
            }
            else
            {
                InventoryStackView fishView = Action.Context.References.InventoryStackViews[Action.FishStack.Description.Id];
                BattleController.BattleUiController.FishingFollowNotify(
                    LocalizationManager.GetTermTranslation(fishView.Name),
                    fishView.Sprite,
                    (float)Action.FishMass,
                    Action.Record,
                    Action.FishStack.FishDescription.Grade,
                    (float)Action.FishPoints,
                    Action.FishStack.FishDescription.IsFullNotification);
                Manager.SoundManager.PlaySound(Action.FishStack.FishDescription.FishCatchSound, _characterController.CharacterContainer.Transfrom);
                if (score > 1f)
                {
                    InventoryStackView chestView = Action.Context.References.InventoryStackViews[Action.RewardInfo.Stack];
                    BattleController.BattleUiController.ChestFishingFollowNotify(
                        LocalizationManager.GetTermTranslation(chestView.Name),
                        chestView.Sprite,
                        ViewDescription.ChestRewardShowDelay);
                }
                ShowPerfectGame();
            }
            if (!_fishingStopped)
            {
                _characterAnimator.StopFishing(_score > 0f, GetRodFish());
                _fishingStopped = true;
            }
        }

        // PORTED_RVA: 0x4651d08
        private string GetRodFish()
        {
            if (_score <= 0f)
            {
                return string.Empty;
            }
            return ViewDescription.GetRodFishId(Action.FishStack.Description.Id);
        }

        // PORTED_RVA: 0x4651ae8
        private void ShowPerfectGame()
        {
            if (!_fishingProgress.PerfectGame)
            {
                return;
            }
            CharacterController player = BattleController.Characters[Manager.Player.Character];
            _hudsManager.ShowHud(
                LocalizationManager.GetTermTranslation("ui_notify_excellent_fishing"),
                HpHudType.Heal,
                player.CharacterContainer.Transfrom,
                BattleController.BattleUiController.Container.MainCanvas,
                BattleController.CameraSystemController.LocationCamera);
        }

        // PORTED_RVA: 0x4651d9c
        protected override void OnActionComplete(ILocationAction action)
        {
            if (!_fishingStopped)
            {
                _characterAnimator.StopFishing(false, string.Empty);
                _fishingStopped = true;
            }
            StopNibblingSound();
            _characterAnimator.HideFishingRod();
            _characterAnimator.FishingFinal();
            _characterAnimator.StopActionStance(Action.StopCountdown);
            _rodReelSound?.Stop();
        }

        // PORTED_RVA: 0x4651ec4
        protected override void OnDispose()
        {
            _hudsManager.Dispose();
            base.OnDispose();
            Detach();
        }
    }
}
