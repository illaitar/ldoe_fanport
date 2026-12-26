// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.PlaceMineLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Game.Battle.LootObjects;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class PlaceMineLocationActionView : LocationActionView<PlaceMineLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly CharacterController _characterController;
        private MinePoolController _handedMineController;
        private string _mineObjectModelIndex;
        private LootChestProgressBarController _progressBar;
        private MinimapIconController _iconController;
        private readonly Vector3 _handsPosition = new Vector3(0.13f, 0.23f, -0.07f);
        private readonly Vector3 _handsRotation = new Vector3(50f, -12f, 103f);

        // PORTED_RVA: 0x463e990
        public PlaceMineLocationActionView(GameManager manager, BattleController battleController, PlaceMineLocationAction action)
            : base(manager, battleController, action)
        {
            _characterController = BattleController.Characters[Action.OwnerCharacter];
        }

        // PORTED_RVA: 0x463ead0
        protected override void OnInit()
        {
            base.OnInit();
            Attach();
        }

        // PORTED_RVA: 0x463ebf8
        private void OnStartPrepare()
        {
            CharacterAnimatorController animator = _characterController.CharacterContainer.AnimatorController;
            animator.ActivateWeapon(false);
            animator.ActivateTool(false);
            animator.SetMine();

            KeyValuePair<GameObject, ILocationObjectController> minePair = BattleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair(Action.MineObjectModel);
            LyingObjectContainer container = (LyingObjectContainer)minePair.Value.Container;
            _iconController = container.GetComponentInChildren<MinimapIconController>();
            if (_iconController != null)
            {
                _iconController.GameObject.SetSafeActive(false);
            }

            container.RootTransform.localPosition = _handsPosition;
            container.RootTransform.rotation = Quaternion.Euler(_handsRotation);
            container.RootTransform.SetParent(_characterController.CharacterContainer.AnimatorController.RightHandTransform, false);
        }

        // PORTED_RVA: 0x463eeb8
        private void OnStartPlace()
        {
            Transform mineTransform = BattleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair(Action.MineObjectModel).Key.transform;
            mineTransform.position = Action.MineObjectModel.Position;
            mineTransform.SetParent(BattleController.LocationController.CachedTransform, true);

            double duration = Math.Max(0.0, Action.Description.Delay - Action.Description.PlaceDelay);
            _progressBar = Manager.CacheManager.Take<LootChestProgressBarController>(CacheType.Object, "loot_progress_bar");
            _progressBar.Init(Manager.CacheManager, Manager.TsNow, BattleController.BattleUiController.MainCanvas, BattleController.BattleUiController.Container.MainCamera);
            _progressBar.Show(new FollowTransformTarget(_characterController.CachedTransform, true), duration, 1f, Vector3.up * 160f);
        }

        // PORTED_RVA: 0x463f194
        protected override void OnActionComplete(ILocationAction action)
        {
            Detach();
            if (Action.Activated)
            {
                if (_iconController != null)
                {
                    _iconController.GameObject.SetSafeActive(true);
                    _iconController.Init();
                }
                return;
            }

            _characterController.CharacterContainer.AnimatorController.StopActionStance(true);
        }

        // PORTED_RVA: 0x463eb20
        private void Attach()
        {
            Action.StartPrepare += OnStartPrepare;
            Action.StartPlace += OnStartPlace;
        }

        // PORTED_RVA: 0x463f274
        private void Detach()
        {
            Action.StartPrepare -= OnStartPrepare;
            Action.StartPlace -= OnStartPlace;
        }

        // PORTED_RVA: 0x463f34c
        protected override void OnDispose()
        {
            base.OnDispose();
            if (_progressBar != null && _progressBar.IsInited)
            {
                _progressBar.Dispose();
                _progressBar = null;
            }
        }
    }
}
