// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.PrepareToThrowItemLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.ThrowableItems;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class PrepareToThrowItemLocationActionView : LocationActionView<PrepareToThrowItemLocationAction, PrepareToThrowItemLocationActionViewDescription>
    {
        private const float _angleSpeed = 1f;
        private readonly LineRenderer _trajectoryLineRenderer;
        private readonly List<Vector3> _points;
        private readonly float _tan;
        private readonly CharacterController _characterController;
        private ThrowableItemController _itemController;
        private float _rotationParam;
        private Quaternion _oldRotation;
        private float _currentThrowLayerWeight;

        // PORTED_RVA: 0x4641904
        public PrepareToThrowItemLocationActionView(GameManager manager, BattleController battleController, PrepareToThrowItemLocationAction action)
            : base(manager, battleController, action)
        {
            LineRenderer prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).GetComponent<LineRenderer>(ViewDescription.TrajectoryPrefab);
            _trajectoryLineRenderer = global::UnityEngine.Object.Instantiate(prefab, battleController.LocationController.transform);
            _trajectoryLineRenderer.transform.position = action.CharacterModel.Position;
            _trajectoryLineRenderer.gameObject.SetActive(true);
            _tan = Mathf.Tan(action.InventoryStackDescription.ThrowData.ThrowAngle * Mathf.Deg2Rad);
            _points = new List<Vector3>();
            _characterController = battleController.Characters[Action.CharacterModel];
            _oldRotation = _characterController.CharacterContainer.Transfrom.rotation;
            _rotationParam = 0f;
            Attach();
            OnStart();
        }

        // PORTED_RVA: 0x4641c08
        private void Attach()
        {
            Action.OnStartStandardThrowing += OnStandardThrowing;
            Action.OnReadyToThrow += OnReadyToThrow;
            Action.OnCancelPreparingToThrow += OnCancelPreparingToThrow;
            Action.OnUpdate += OnUpdateAction;
        }

        // PORTED_RVA: 0x4641e98
        private void Detach()
        {
            Action.OnStartStandardThrowing -= OnStandardThrowing;
            Action.OnReadyToThrow -= OnReadyToThrow;
            Action.OnCancelPreparingToThrow -= OnCancelPreparingToThrow;
            Action.OnUpdate -= OnUpdateAction;
        }

        // PORTED_RVA: 0x4641d98
        private void OnStart()
        {
            InventoryStackView itemView = Manager.References.InventoryStackViews[Action.InventoryStackDescription.Id];
            _itemController = Manager.CacheManager.Take<ThrowableItemController>(CacheType.Object, itemView.PoolItemId);
            _itemController.Init(Manager);
            _characterController.CharacterContainer.AnimatorController.SetThrowItem(_itemController);
        }

        // PORTED_RVA: 0x4642028
        private void OnStandardThrowing()
        {
            Action.OnStartStandardThrowing -= OnStandardThrowing;
            _characterController.CharacterContainer.AnimatorController.PrepareToThrowItem();
        }

        // PORTED_RVA: 0x46420d8
        private void OnReadyToThrow()
        {
            Action.OnReadyToThrow -= OnReadyToThrow;
            _characterController.CharacterContainer.AnimatorController.ReadyToThrowItem();
        }

        // PORTED_RVA: 0x4642188
        private void OnUpdateAction(double deltaTime)
        {
            Quaternion rotation = _characterController.CharacterContainer.Transfrom.rotation;
            float angle = ConvertAngle((rotation * Quaternion.Inverse(_oldRotation)).eulerAngles.y);
            _rotationParam = Mathf.Lerp(_rotationParam, Mathf.Clamp(angle, -1f, 1f), (float)deltaTime * 5f);
            _characterController.CharacterContainer.AnimatorController.SetRotationParameter(_rotationParam);
            _oldRotation = rotation;
            if (!Action.IsWorkWithDpadComplete)
            {
                DrawTrajectory();
                _currentThrowLayerWeight = Mathf.Lerp(_currentThrowLayerWeight, 1f, (float)deltaTime * 5f);
                _characterController.CharacterContainer.AnimatorController.SetThrowDistance(Action.Speed, _currentThrowLayerWeight);
            }
        }

        // PORTED_RVA: 0x46423a4
        private static float ConvertAngle(float angle)
        {
            return angle >= 180f ? angle - 360f : angle;
        }

        // PORTED_RVA: 0x46423c4
        private void DrawTrajectory()
        {
            _trajectoryLineRenderer.transform.position = Action.CharacterModel.Position + Quaternion.AngleAxis(Action.CharacterModel.Rotation.y, Vector3.up) * ViewDescription.TrajectoryStartingPoint;
            ThrowDataDescription throwData = Action.InventoryStackDescription.ThrowData;
            float speedFactor = Action.Speed;
            Vector3 direction;
            if (speedFactor < 0.1f)
            {
                direction = Quaternion.AngleAxis(Action.CharacterModel.Rotation.y - 90f, Vector3.up) * Vector3.right;
                speedFactor = 0.1f;
            }
            else
            {
                direction = Action.Direction;
            }

            float speed = Mathf.Lerp(throwData.ThrowMinDistance, throwData.ThrowMaxDistance, speedFactor);
            Vector3 velocity = direction * speed;
            velocity.y = velocity.magnitude * _tan;
            _points.Clear();
            float t = 0f;
            Vector3 point;
            do
            {
                point = velocity * t + Physics.gravity * (t * t) * 0.5f;
                _points.Add(point);
                t += 0.1f;
            } while (point.y >= -1f);

            _trajectoryLineRenderer.positionCount = _points.Count;
            _trajectoryLineRenderer.SetPositions(_points.ToArray());
        }

        // PORTED_RVA: 0x464280c
        private void OnCancelPreparingToThrow()
        {
            _characterController.CharacterContainer.AnimatorController.CancelThrowItem();
            Manager.CacheManager.Release(_itemController);
        }

        // PORTED_RVA: 0x4642858
        protected override void OnActionComplete(ILocationAction action)
        {
            Detach();
            global::UnityEngine.Object.Destroy(_trajectoryLineRenderer.gameObject);
        }

        // PORTED_RVA: 0x46428d4
        protected override void OnDispose()
        {
            Detach();
            base.OnDispose();
        }
    }
}
