// PORTED_CLASS: Assets.Core.Game.Battle.Target.TargetCheckerController`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class TargetCheckerController<T> where T : class, global::Assets.Core.Game.Battle.Target.ITargetController
    {
        public global::System.Action<T> OnVisionChange;
        public global::System.Action<T> TriggerEnter;
        public global::System.Action<T> TriggerExit;
        private readonly global::System.Collections.Generic.HashSet<T> _visibleObjects =
            new global::System.Collections.Generic.HashSet<T>();
        private readonly global::System.Collections.Generic.HashSet<T> _destroyObservedObjects =
            new global::System.Collections.Generic.HashSet<T>();
        private readonly global::Assets.Core.Models.Characters.CharacterModel _model;
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Battle.Target.TargetController _targetController;
        private readonly global::Assets.Core.Game.Battle.Target.MarckController _marckController;
        private readonly global::Assets.Core.Models.State.IState _canUseState;
        private readonly global::Client.Models.References.References _references;
        private T _manualTarget;
        private bool _isVisible;
        private bool _isEnabled;

        // PORTED_RVA: 0x7babfb0
        // PORTED_RVA: 0x7babfb8
        public T CurrentTarget { get; private set; }

        // PORTED_RVA: 0x7babfc0
        public T ManualTarget
        {
            get => _manualTarget;
        }

        // PORTED_RVA: 0x7babfc8
        public TargetCheckerController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Target.TargetController targetController, global::Assets.Core.Models.Characters.CharacterModel model, global::Assets.Core.Game.Battle.Target.MarckController marckController)
        {
            _model = model;
            _manager = manager;
            _targetController = targetController;
            _marckController = marckController;
            _references = manager.References;
            _marckController.TriggerEnter += OnTriggerEnter;
            _marckController.TriggerExit += OnTriggerExit;
            _canUseState = _model.States["can_use_target"];
            _isEnabled = true;
            _isVisible = _model.IsPlayerCreated;
        }

        // PORTED_RVA: 0x7bac268
        public void SetActiveVisual(bool state)
        {
            if (_model.IsPlayerCreated)
            {
                _isVisible = state;
            }
        }

        // PORTED_RVA: 0x7bac28c
        public void SetEnabled(bool state)
        {
            if (_marckController.Container.Collider.enabled != state)
            {
                SetManualTarget(null);
                ClearTargets();
                UnobserveAllTargets();
                CallChangeTarget(null);
                _marckController.Container.Collider.enabled = state;
                _isEnabled = state;
            }
        }

        // PORTED_RVA: 0x7bac34c
        public void OnTriggerEnter(global::UnityEngine.Collider other)
        {
            if (_canUseState.Activated && _isEnabled && other.TryGetComponent<T>(out T target))
            {
                if (TriggerEnter != null && target.CheckUse())
                {
                    TriggerEnter(target);
                }

                if (_visibleObjects.Add(target))
                {
                    ObserveTargetDestroy(target);
                }
            }
        }

        // PORTED_RVA: 0x7bac510
        private void OnDestroyObject(global::Assets.Core.Game.Battle.Target.ITargetController controller)
        {
            T target = (T)controller;
            UnobserveTargetDestroy(target);
            _visibleObjects.Remove(target);
            if (_manualTarget == controller)
            {
                SetManualTarget(null);
            }
        }

        // PORTED_RVA: 0x7bac5e0
        public void DestroyObject(global::Assets.Core.Game.Battle.Target.ITargetController controller)
        {
            T target = (T)controller;
            UnobserveTargetDestroy(target);
            _visibleObjects.Remove(target);
            if (_manualTarget == controller)
            {
                SetManualTarget(null);
            }
            Update();
        }

        // PORTED_RVA: 0x7bac6b4
        public void OnTriggerExit(global::UnityEngine.Collider other)
        {
            if (_canUseState.Activated && other.TryGetComponent<T>(out T target))
            {
                if (TriggerExit != null)
                {
                    TriggerExit(target);
                }
                _visibleObjects.Remove(target);
                if (_manualTarget != target)
                {
                    UnobserveTargetDestroy(target);
                }
            }
        }

        // PORTED_RVA: 0x7bac7f0
        public bool TrySetManualTarget(T target)
        {
            if (CanSetManualTarget(target))
            {
                if (_manualTarget != target)
                {
                    SendManualTargetAnalytic("drop_target", _manualTarget);
                    SendManualTargetAnalytic("select_target", target);
                }
                UnobserveManualTargetIfNeeded();
                SetManualTarget(target);
                ObserveTargetDestroy(target);
                Update();
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x7bac8ec
        public void ClearManualTarget()
        {
            T manualTarget = _manualTarget;
            if (manualTarget == null)
            {
                return;
            }

            SetManualTarget(null);
            if (!_visibleObjects.Contains(manualTarget))
            {
                UnobserveTargetDestroy(manualTarget);
            }
            SendManualTargetAnalytic("drop_target", manualTarget);
            Update();
        }

        // PORTED_RVA: 0x7bac9b8
        public bool CanSetManualTarget(T target)
        {
            if (!IsValidTarget(target))
            {
                return false;
            }

            if (!(target.LocationObject is global::Assets.Core.Models.Characters.CharacterModel characterModel) || characterModel.IsPlayerCreated)
            {
                return false;
            }

            if (characterModel.States.ContainsKey("hidden_icon"))
            {
                return !characterModel.States["hidden_icon"].Activated;
            }

            return true;
        }

        // PORTED_RVA: 0x7bacc34
        public void Update()
        {
            if (!_canUseState.Activated || !_isEnabled)
            {
                return;
            }

            T bestTarget = GetManualTarget();
            global::UnityEngine.Transform self = _marckController.Container.Transform;
            if (bestTarget == null)
            {
                float bestRank = 0f;
                foreach (T target in _visibleObjects)
                {
                    if (IsValidTarget(target))
                    {
                        float rank = CalculateRank(target, self);
                        if (rank > bestRank)
                        {
                            bestTarget = target;
                            bestRank = rank;
                        }
                    }
                }
            }

            CallChangeTarget(bestTarget);
        }

        // PORTED_RVA: 0x7bace58
        private T GetManualTarget()
        {
            if (_model.IsPlayerCreated && _manualTarget != null)
            {
                T manualTarget = _manualTarget;
                if (CanSetManualTarget(manualTarget))
                {
                    return manualTarget;
                }
                SetManualTarget(null);
                if (!_visibleObjects.Contains(manualTarget))
                {
                    UnobserveTargetDestroy(manualTarget);
                }
            }
            return null;
        }

        // PORTED_RVA: 0x7bacef8
        private bool IsValidTarget(T target)
        {
            if (target != null && target.IsInitialized)
            {
                return target.CheckUse(_model);
            }
            return false;
        }

        // PORTED_RVA: 0x7bad010
        private float CalculateRank(T target, global::UnityEngine.Transform self)
        {
            global::UnityEngine.Vector3 toTarget = target.Transform.position - self.position;
            return CalculateProximity(toTarget.magnitude, target)
                * CalculateRadiusImpact(target)
                * CalculateDirectionMultiplier(toTarget, self)
                * DefinePriority(target);
        }

        // PORTED_RVA: 0x7bad1b4
        private float CalculateProximity(float distance, T target)
        {
            return global::UnityEngine.Mathf.Exp((1f - distance) / target.Radius);
        }

        // PORTED_RVA: 0x7bad270
        private float CalculateRadiusImpact(T target)
        {
            return 1f - target.Radius * 0.1f;
        }

        // PORTED_RVA: 0x7bad328
        private float CalculateDirectionMultiplier(global::UnityEngine.Vector3 toTarget, global::UnityEngine.Transform self)
        {
            float num = (global::UnityEngine.Vector3.Dot(toTarget.normalized, self.forward) + 1f) * 0.5f;
            return (num * num + 1f) * 0.5f;
        }

        // PORTED_RVA: 0x7bad448
        private float DefinePriority(T target)
        {
            global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject = target.LocationObject;
            if (locationObject != null)
            {
                string locationObjectId = locationObject.LocationObjectId;
                if (locationObjectId != null && _references.LocationObjectDescriptions.TryGetValue(locationObjectId, out global::Assets.Core.Models.Users.LocationObject.LocationObjectDescription description))
                {
                    return description.UsePriority;
                }
            }
            return 1f;
        }

        // PORTED_RVA: 0x7bad5bc
        private void CallChangeTarget(T controller)
        {
            if (CurrentTarget != controller)
            {
                CurrentTarget = controller;
                if (OnVisionChange != null)
                {
                    OnVisionChange(CurrentTarget);
                }

                if (!_model.IsPlayerCreated)
                {
                    return;
                }

                if (_isVisible && CurrentTarget != null)
                {
                    _targetController.Show(CurrentTarget, global::UnityEngine.Vector3.one * CurrentTarget.Radius);
                }
                else
                {
                    _targetController.Hide();
                }
            }

            if (!_model.IsPlayerCreated)
            {
                return;
            }

            if (!_isVisible)
            {
                _targetController.Hide();
            }
            else if (!_targetController.ShowOnTarget && CurrentTarget != null)
            {
                _targetController.Show(CurrentTarget, global::UnityEngine.Vector3.one * CurrentTarget.Radius);
            }

            if (_targetController.ShowOnTarget && CurrentTarget is global::Assets.Core.Game.Battle.Target.IEnemyTargetController)
            {
                _targetController.SetManualMode(CurrentTarget == _manualTarget);
            }
        }

        // PORTED_RVA: 0x7bad8dc
        private void ClearTargets()
        {
            foreach (T target in _visibleObjects)
            {
                if (target != _manualTarget)
                {
                    UnobserveTargetDestroy(target);
                }
            }
            _visibleObjects.Clear();
        }

        // PORTED_RVA: 0x7bada0c
        private void ObserveTargetDestroy(T target)
        {
            if (target != null && _destroyObservedObjects.Add(target))
            {
                target.OnDestroyObject += OnDestroyObject;
            }
        }

        // PORTED_RVA: 0x7badb24
        private void UnobserveTargetDestroy(T target)
        {
            if (target != null && _destroyObservedObjects.Remove(target))
            {
                target.OnDestroyObject -= OnDestroyObject;
            }
        }

        // PORTED_RVA: 0x7badc40
        private void UnobserveManualTargetIfNeeded()
        {
            if (_manualTarget != null && !_visibleObjects.Contains(_manualTarget))
            {
                UnobserveTargetDestroy(_manualTarget);
            }
        }

        // PORTED_RVA: 0x7badca8
        private void SendManualTargetAnalytic(string action, T target)
        {
            if (target != null && _model.IsPlayerCreated && target.LocationObject is global::Assets.Core.Models.Characters.CharacterModel characterModel)
            {
                _manager.AnalyticsManager.SendManualTargetTrack(action, characterModel);
            }
        }

        // PORTED_RVA: 0x7baddbc
        private void SetManualTarget(T target)
        {
            if (_manualTarget == target)
            {
                return;
            }
            _manualTarget = target;
            _model.SetManualTarget(target?.LocationObject as global::Assets.Core.Models.Characters.CharacterModel);
        }

        // PORTED_RVA: 0x7baded0
        private void UnobserveAllTargets()
        {
            foreach (T target in _destroyObservedObjects)
            {
                target.OnDestroyObject -= OnDestroyObject;
            }
            _destroyObservedObjects.Clear();
        }

        // PORTED_RVA: 0x7bae0b8
        public void HideController()
        {
            if (_targetController != null && _model.IsPlayerCreated)
            {
                _targetController.Hide();
            }
        }

        // PORTED_RVA: 0x7bae14c
        public void Dispose()
        {
            if (_marckController != null)
            {
                _marckController.TriggerEnter -= OnTriggerEnter;
                _marckController.TriggerExit -= OnTriggerExit;
            }

            OnVisionChange = null;
            CurrentTarget = null;
            SetManualTarget(null);
            ClearTargets();
            UnobserveAllTargets();
            HideController();
        }
    }
}
