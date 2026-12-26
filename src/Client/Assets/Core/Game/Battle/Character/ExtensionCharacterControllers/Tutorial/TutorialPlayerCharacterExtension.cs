// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial.TutorialPlayerCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Resources;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial
{
    public class TutorialPlayerCharacterExtension : CharacterExtensionBase<ExtensionControllerDescription>
    {
        private readonly IResource _tutorialResource;
        private readonly List<ITargetController> _visibleObjects = new List<ITargetController>();
        private readonly TutorialDescription _tutorialDescription;
        private readonly Queue<ITargetController> _removeObjects = new Queue<ITargetController>();
        private SecondsRateModelView _tickModel;
        private bool _tutorialActive;
        private bool _inited;
        private int _currentStep;
        private Transform _containerTransform;
        private ITargetController _currentTarget;
        private MarckController _markEnemyController;
        private GameObject _gameObjectEnemyMarkController;
        private MarckController _markUseController;
        private GameObject _gameObjectUseMarkController;
        private GameObject _gameObjectArrow;
        private TutorialTargetController _targetController;
        private GameObject _gameObjectTargetController;
        private TutorialExitController _arrowController;

        // PORTED_RVA: 0x4bd8474
        public TutorialPlayerCharacterExtension(GameManager manager, BattleController battleController, CharacterController controller, ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
            _tutorialDescription = _manager.References.TutorialDescription;
            _tutorialResource = _manager.Player.Stats[_tutorialDescription.ResourceId];
        }

        // PORTED_RVA: 0x4bd8668
        protected override void OnActivate()
        {
            if (_inited)
            {
                return;
            }

            UpdateTutorialActive();
            if (!_tutorialActive)
            {
                return;
            }

            if (_controller.Model.Stats["health"].GetAmount() <= 0.0)
            {
                return;
            }

            _inited = true;

            GameObject enemyMarkPrefab = _manager.LoadManager.GetLoader(LoaderType.Character).Get<GameObject>("prefab_tutorial_enemy_mark_controller");
            _gameObjectEnemyMarkController = UnityEngine.Object.Instantiate(enemyMarkPrefab, _controller.CachedTransform);
            _markEnemyController = _gameObjectEnemyMarkController.GetComponent<MarckController>();

            GameObject objectMarkPrefab = _manager.LoadManager.GetLoader(LoaderType.Character).Get<GameObject>("prefab_tutorial_object_mark_controller");
            _gameObjectUseMarkController = UnityEngine.Object.Instantiate(objectMarkPrefab, _controller.CachedTransform);
            _markUseController = _gameObjectUseMarkController.GetComponent<MarckController>();

            GameObject notifyPrefab = _manager.LoadManager.GetLoader(LoaderType.Character).Get<GameObject>("prefab_tutorial_notify_controller");
            _gameObjectTargetController = UnityEngine.Object.Instantiate(notifyPrefab, _battleController.LocationController.LocationContainer.LocationTransform);
            _targetController = _gameObjectTargetController.GetComponent<TutorialTargetController>();
            _targetController.Hide();

            _tickModel = _manager.ModelView.SecondsRate;

            GameObject pointerPrefab = _manager.LoadManager.GetLoader(LoaderType.Character).Get<GameObject>("prefab_tutorial_pointer_controller");
            _gameObjectArrow = UnityEngine.Object.Instantiate(pointerPrefab, _battleController.LocationController.LocationContainer.LocationTransform);
            _arrowController = _gameObjectArrow.GetComponent<TutorialExitController>();
            _arrowController.SetAngleRotator(new LocationExitAngleRotator(Vector2.one));
            _arrowController.Hide();

            UpdateExitArrow();
            AttachModelViewEvent();
            AttachModelEvent();
            _markEnemyController.Init();
            _markUseController.Init();
        }

        // PORTED_RVA: 0x4bd91ac
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bd8bf8
        private void UpdateTutorialActive()
        {
            _currentStep = (int)_tutorialResource.GetAmount();
            _tutorialActive = _currentStep < _tutorialDescription.EndAmount;
        }

        // PORTED_RVA: 0x4bd90bc
        private void AttachModelEvent()
        {
            _tutorialResource.AmountChanged += OnAmountChanged;
        }

        // PORTED_RVA: 0x4bd91b0
        private void DettachModelEvent()
        {
            _tutorialResource.AmountChanged -= OnAmountChanged;
        }

        // PORTED_RVA: 0x4bd92a4
        private void OnAmountChanged(IResource resource, double oldValue, double newValue)
        {
            _currentStep = (int)newValue;
            UpdateTutorialActive();
            if (Math.Abs(oldValue - newValue) > 0.001f && _targetController != null)
            {
                _targetController.Hide();
            }

            UpdateExitArrow();
            if (!_tutorialActive)
            {
                OnDeactivate();
            }
        }

        // PORTED_RVA: 0x4bd8cd4
        private void UpdateExitArrow()
        {
            bool isExitStep = _tutorialDescription.ExitSteps.Contains(_currentStep);
            if (isExitStep)
            {
                Vector2 locationSize = new Vector2(_battleController.LocationController.LocationScaleX, _battleController.LocationController.LocationScaleZ);
                _arrowController.SetAngleRotator(new LocationExitAngleRotator(locationSize));
                _arrowController.UpdateArrow();
                _arrowController.Show(_controller.CharacterContainer.UseMarckController, Vector3.one);
            }

            if (_tutorialDescription.ArrowSteps.Contains(_currentStep))
            {
                return;
            }

            if (!isExitStep)
            {
                _arrowController.Hide();
            }

            if (_tutorialDescription.IsUiArrow)
            {
                _battleController.BattleUiController.Container.FollowPointer.StopFollow();
            }
        }

        // PORTED_RVA: 0x4bd8ea4
        private void AttachModelViewEvent()
        {
            LocalizationManager.OnLocalizeEvent += OnLocalizeEvent;
            _markEnemyController.TriggerEnter += OnTriggerEnter;
            _markEnemyController.TriggerExit += OnTriggerExit;
            _markUseController.TriggerEnter += OnTriggerEnter;
            _markUseController.TriggerExit += OnTriggerExit;
            _tickModel.OnTick += OnTick;
        }

        // PORTED_RVA: 0x4bd93b8
        private void OnLocalizeEvent()
        {
            if (_currentStep >= _tutorialDescription.StepText.Count)
            {
                return;
            }

            _targetController.SetText(_tutorialDescription.StepText[_currentStep]);
        }

        // PORTED_RVA: 0x4bd9450
        private void DetachModelViewEvent()
        {
            LocalizationManager.OnLocalizeEvent -= OnLocalizeEvent;
            _markEnemyController.TriggerEnter -= OnTriggerEnter;
            _markEnemyController.TriggerExit -= OnTriggerExit;
            _markUseController.TriggerEnter -= OnTriggerEnter;
            _markUseController.TriggerExit -= OnTriggerExit;
            _tickModel.OnTick -= OnTick;
        }

        // PORTED_RVA: 0x4bd9668
        private void OnTick()
        {
            if (!_inited)
            {
                return;
            }

            float minDistanceSqr = float.MaxValue;
            ITargetController nearestTarget = null;
            foreach (ITargetController target in _visibleObjects)
            {
                if (target.LocationObject == null)
                {
                    _removeObjects.Enqueue(target);
                }

                if (target.LocationObject != null
                    && target.IsInitialized
                    && _tutorialDescription.ObjectIds[_currentStep].Contains(target.LocationObject.LocationObjectId)
                    && _tutorialActive
                    && target.CheckUse(false))
                {
                    _containerTransform = _markEnemyController.Container.Transform;
                    Vector3 diff = _containerTransform.position - target.Transform.position;
                    float distSqr = diff.sqrMagnitude;
                    if (distSqr < minDistanceSqr)
                    {
                        minDistanceSqr = distSqr;
                        nearestTarget = target;
                    }
                }
            }

            while (_removeObjects.Count > 0)
            {
                ITargetController removed = _removeObjects.Dequeue();
                removed.OnDestroyObject -= OnDestroyObject;
                _visibleObjects.Remove(removed);
            }

            CallChangeTarget(nearestTarget);
        }

        // PORTED_RVA: 0x4bd9d68
        private void CallChangeTarget(ITargetController controller)
        {
            if (_currentTarget == controller)
            {
                return;
            }

            _currentTarget = controller;
            if (_currentTarget == null)
            {
                _targetController.Hide();
                if (!_tutorialDescription.ExitSteps.Contains(_currentStep))
                {
                    _arrowController.Hide();
                }

                return;
            }

            NotificationDescription notification = _tutorialDescription.GetDescription(controller.LocationObject.LocationObjectId);
            _targetController.SetEnableArrow(notification.EnableArrow);
            _targetController.SetOffset(notification.Offset);
            _targetController.SetText(_tutorialDescription.StepText[_currentStep]);
            _targetController.SetColor(notification.Color);
            _targetController.Show(_currentTarget, Vector3.one);

            if (!_tutorialDescription.ArrowSteps.Contains(_currentStep))
            {
                return;
            }

            if (_tutorialDescription.IsUiArrow)
            {
                _battleController.BattleUiController.Container.FollowPointer.Follow(new FollowTransformTarget(_currentTarget.Transform, true));
            }
            else
            {
                _arrowController.SetAngleRotator(new TargetAngleRotator(_currentTarget.Transform));
                _arrowController.Show(_controller.CharacterContainer.UseMarckController, Vector3.one);
            }
        }

        // PORTED_RVA: 0x4bda25c
        private void OnTriggerExit(Collider other)
        {
            if (!_inited)
            {
                return;
            }

            ITargetController target = other.GetComponent<ITargetController>();
            if (target == null || target.LocationObject == _controller.LocationObject)
            {
                return;
            }

            target.OnDestroyObject -= OnDestroyObject;
            _visibleObjects.Remove(target);
        }

        // PORTED_RVA: 0x4bda438
        private void OnTriggerEnter(Collider other)
        {
            if (!_inited)
            {
                return;
            }

            ITargetController target = other.GetComponent<ITargetController>();
            if (target == null || target.LocationObject == _controller.LocationObject || target.LocationObject == null)
            {
                return;
            }

            _visibleObjects.Add(target);
            target.OnDestroyObject += OnDestroyObject;
        }

        // PORTED_RVA: 0x4bda6c8
        private void OnDestroyObject(ITargetController controller)
        {
            controller.OnDestroyObject -= OnDestroyObject;
            _visibleObjects.Remove(controller);
        }

        // PORTED_RVA: 0x4bda7e4
        private void ClearTargets()
        {
            foreach (ITargetController target in _visibleObjects)
            {
                target.OnDestroyObject -= OnDestroyObject;
            }

            _visibleObjects.Clear();
        }

        // PORTED_RVA: 0x4bdaa14
        protected override void OnDeactivate()
        {
            if (!_inited)
            {
                return;
            }

            _inited = false;
            DettachModelEvent();
            DetachModelViewEvent();
            _markEnemyController.Dispose();
            UnityEngine.Object.Destroy(_gameObjectEnemyMarkController);
            _markUseController.Dispose();
            UnityEngine.Object.Destroy(_gameObjectUseMarkController);
            _targetController.Dispose();
            UnityEngine.Object.Destroy(_gameObjectTargetController);
            _arrowController.Dispose();
            UnityEngine.Object.Destroy(_gameObjectArrow);
            ClearTargets();
        }
    }
}
