// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.PlaceCharacterLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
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
    public class PlaceCharacterLocationActionView : LocationActionView<PlaceCharacterLocationAction, PlaceCharacterLocationActionViewDescription>
    {
        private readonly CharacterController _characterController;
        private GameObject _previewInstance;
        private LootChestProgressBarController _progressBar;
        private ISoundUnit _placeSound;
        private readonly Vector3 _handsPosition = new Vector3(0.255f, 0.53f, -0.215f);
        private readonly Vector3 _handsRotation = new Vector3(-35f, 163f, -100f);
        private const string GetReadyState = "LocationObject_Mobile_Turret_Get_Ready";
        private const float PlaceSoundFadeOut = 0.15f;

        // PORTED_RVA: 0x463dad8
        public PlaceCharacterLocationActionView(GameManager manager, BattleController battleController, PlaceCharacterLocationAction action)
            : base(manager, battleController, action)
        {
            _characterController = BattleController.Characters[Action.OwnerCharacter];
        }

        // PORTED_RVA: 0x463dc18
        protected override void OnInit()
        {
            base.OnInit();
            Attach();
        }

        // PORTED_RVA: 0x463dd40
        private void OnStartPrepare()
        {
            if (!string.IsNullOrEmpty(ViewDescription.PlaceSound))
            {
                _placeSound = Manager.SoundManager.PlaySound(ViewDescription.PlaceSound, _characterController.CharacterContainer.Transfrom, true, 0f, SoundPriority.Important);
            }

            CharacterAnimatorController animator = _characterController.CharacterContainer.AnimatorController;
            animator.ActivateWeapon(false);
            animator.ActivateTool(false);
            animator.SetMine();

            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Character).GetLoadedOrGet<GameObject>(Action.Description.PreviewPrefab);
            if (prefab == null)
            {
                return;
            }

            _previewInstance = global::UnityEngine.Object.Instantiate(prefab, animator.RightHandTransform, false);
            _previewInstance.transform.localPosition = _handsPosition;
            _previewInstance.transform.localRotation = Quaternion.Euler(_handsRotation);

            Animator previewAnimator = _previewInstance.GetComponentInChildren<Animator>();
            if (previewAnimator != null)
            {
                previewAnimator.Play(GetReadyState, 0, 0f);
                previewAnimator.Update(0f);
            }
        }

        // PORTED_RVA: 0x463e054
        private void OnStartPlace()
        {
            if (_previewInstance != null)
            {
                Transform previewTransform = _previewInstance.transform;
                previewTransform.SetParent(BattleController.LocationController.CachedTransform, true);
                previewTransform.position = Action.PlacePosition;
                previewTransform.rotation = Quaternion.Euler(0f, Action.PlaceRotation.y, 0f);
            }

            double duration = Math.Max(0.0, Action.Description.Delay - Action.Description.PlaceDelay);
            _progressBar = Manager.CacheManager.Take<LootChestProgressBarController>(CacheType.Object, "loot_progress_bar");
            _progressBar.Init(Manager.CacheManager, Manager.TsNow, BattleController.BattleUiController.MainCanvas, BattleController.BattleUiController.Container.MainCamera);
            _progressBar.Show(new FollowTransformTarget(_characterController.CachedTransform, true), duration, 1f, Vector3.up * 160f);
        }

        // PORTED_RVA: 0x463e370
        protected override void OnActionComplete(ILocationAction action)
        {
            Detach();
            _characterController.CharacterContainer.AnimatorController.StopActionStance(true);
            DestroyPreview();
            if (!Action.Activated)
            {
                StopPlaceSound();
            }
        }

        // PORTED_RVA: 0x463e548
        private void StopPlaceSound()
        {
            if (_placeSound != null)
            {
                _placeSound.Stop(PlaceSoundFadeOut);
                _placeSound = null;
            }
        }

        // PORTED_RVA: 0x463e4a8
        private void DestroyPreview()
        {
            if (_previewInstance != null)
            {
                global::UnityEngine.Object.Destroy(_previewInstance);
                _previewInstance = null;
            }
        }

        // PORTED_RVA: 0x463dc68
        private void Attach()
        {
            Action.StartPrepare += OnStartPrepare;
            Action.StartPlace += OnStartPlace;
        }

        // PORTED_RVA: 0x463e3d0
        private void Detach()
        {
            Action.StartPrepare -= OnStartPrepare;
            Action.StartPlace -= OnStartPlace;
        }

        // PORTED_RVA: 0x463e60c
        protected override void OnDispose()
        {
            base.OnDispose();
            DestroyPreview();
            if (_progressBar != null && _progressBar.IsInited)
            {
                _progressBar.Dispose();
                _progressBar = null;
            }
        }
    }
}
