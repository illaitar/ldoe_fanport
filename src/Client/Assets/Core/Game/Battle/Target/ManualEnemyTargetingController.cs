// PORTED_CLASS: Assets.Core.Game.Battle.Target.ManualEnemyTargetingController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public sealed class ManualEnemyTargetingController
    {
        private readonly int _characterTriggerLayerMask;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Target.TargetHit> _hits;
        private global::Assets.Core.Game.Battle.BattleController _battleController;
        private global::UnityEngine.Camera _camera;
        private bool _inited;

        // PORTED_RVA: 0x4a73794
        public void Init(global::Assets.Core.Game.Battle.BattleController battleController)
        {
            if (!battleController.Location.Description.DisableManualTargeting)
            {
                _battleController = battleController;
                _camera = _battleController.CameraSystemController.LocationCamera;
                global::Assets.Core.Game.Battle.Touch.TouchController.OnSimpleTap += OnSimpleTap;
                _inited = true;
            }
        }

        // PORTED_RVA: 0x4a73890
        public void Update()
        {
            if (_inited && _battleController.IsSystemsWorking)
            {
                global::Assets.Core.Game.Battle.Target.TargetCheckerController<global::Assets.Core.Game.Battle.Target.IEnemyTargetController> enemyTargetChecker =
                    GetCurrentCharacterController().EnemyTargetChecker;
                if (enemyTargetChecker != null && enemyTargetChecker.ManualTarget != null && !IsTargetOnScreen(enemyTargetChecker.ManualTarget))
                {
                    enemyTargetChecker.ClearManualTarget();
                }
            }
        }

        // PORTED_RVA: 0x4a73c00
        private void OnSimpleTap(global::Assets.Core.Game.Battle.Touch.TouchControllerGesture gesture)
        {
            if (!_inited || !_battleController.IsSystemsWorking)
            {
                return;
            }
            if (_battleController.BattleUiModelView.UiSelection.Item != global::Assets.Core.Game.Battle.UiState.Main)
            {
                return;
            }
            if (global::Assets.Core.Game.Battle.Touch.TouchController.IsFingerOverUIElement(gesture.FingerId) || gesture.TouchInfo.StartedOverUI)
            {
                return;
            }

            global::Assets.Core.Game.Battle.Target.TargetCheckerController<global::Assets.Core.Game.Battle.Target.IEnemyTargetController> enemyTargetChecker =
                GetCurrentCharacterController().EnemyTargetChecker;
            if (enemyTargetChecker == null)
            {
                return;
            }

            global::Assets.Core.Game.Battle.Target.IEnemyTargetController target = GetTargetByTap(gesture.Position, enemyTargetChecker);
            if (target != null)
            {
                enemyTargetChecker.TrySetManualTarget(target);
            }
            else
            {
                enemyTargetChecker.ClearManualTarget();
            }
        }

        // PORTED_RVA: 0x4a73d78
        private global::Assets.Core.Game.Battle.Target.IEnemyTargetController GetTargetByTap(global::UnityEngine.Vector2 screenPosition, global::Assets.Core.Game.Battle.Target.TargetCheckerController<global::Assets.Core.Game.Battle.Target.IEnemyTargetController> enemyTargetChecker)
        {
            _hits.Clear();
            global::UnityEngine.Ray ray = _camera.ScreenPointToRay(screenPosition);
            global::UnityEngine.RaycastHit[] hits = global::UnityEngine.Physics.RaycastAll(ray, float.MaxValue, _characterTriggerLayerMask, global::UnityEngine.QueryTriggerInteraction.Collide);
            for (int i = 0; i < hits.Length; i++)
            {
                global::UnityEngine.RaycastHit hit = hits[i];
                global::Assets.Core.Game.Battle.Target.DoorTriggerController doorTrigger = hit.collider.GetComponent<global::Assets.Core.Game.Battle.Target.DoorTriggerController>();
                if (doorTrigger != null && doorTrigger.Inited && TryGetEnemyTarget(doorTrigger, enemyTargetChecker, out global::Assets.Core.Game.Battle.Target.IEnemyTargetController target) && !ContainsHit(target))
                {
                    _hits.Add(new global::Assets.Core.Game.Battle.Target.TargetHit(target, hit.distance));
                }
            }

            if (_hits.Count == 0)
            {
                return null;
            }

            _hits.Sort(CompareHits);
            return GetNextTarget(enemyTargetChecker.ManualTarget);
        }

        // PORTED_RVA: 0x4a74208
        private global::Assets.Core.Game.Battle.Target.IEnemyTargetController GetNextTarget(global::Assets.Core.Game.Battle.Target.IEnemyTargetController currentManualTarget)
        {
            if (currentManualTarget == null)
            {
                return _hits[0].Target;
            }

            for (int i = 0; i < _hits.Count; i++)
            {
                if (_hits[i].Target == currentManualTarget)
                {
                    if (_hits.Count == 1)
                    {
                        return null;
                    }
                    return _hits[(i + 1) % _hits.Count].Target;
                }
            }

            return _hits[0].Target;
        }

        // PORTED_RVA: 0x4a740dc
        private static bool TryGetEnemyTarget(global::Assets.Core.Game.Battle.Target.DoorTriggerController doorTriggerController, global::Assets.Core.Game.Battle.Target.TargetCheckerController<global::Assets.Core.Game.Battle.Target.IEnemyTargetController> enemyTargetChecker, out global::Assets.Core.Game.Battle.Target.IEnemyTargetController target)
        {
            target = doorTriggerController.CharacterController?.CharacterContainer?.EnemyMarckController;
            if (!enemyTargetChecker.CanSetManualTarget(target))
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

        // PORTED_RVA: 0x4a742dc
        private static int CompareHits(global::Assets.Core.Game.Battle.Target.TargetHit first, global::Assets.Core.Game.Battle.Target.TargetHit second)
        {
            return first.Distance.CompareTo(second.Distance);
        }

        // PORTED_RVA: 0x4a7416c
        private bool ContainsHit(global::Assets.Core.Game.Battle.Target.IEnemyTargetController target)
        {
            for (int i = 0; i < _hits.Count; i++)
            {
                if (_hits[i].Target == target)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4a739f8
        private bool IsTargetOnScreen(global::Assets.Core.Game.Battle.Target.IEnemyTargetController target)
        {
            if (target == null || !target.IsInitialized || target.Transform == null)
            {
                return false;
            }

            global::UnityEngine.Vector3 viewportPoint = _camera.WorldToViewportPoint(target.Transform.position);
            return viewportPoint.z > 0f && viewportPoint.x >= 0f && viewportPoint.x <= 1f && viewportPoint.y >= 0f && viewportPoint.y <= 1f;
        }

        // PORTED_RVA: 0x4a73934
        private global::Assets.Core.Game.Battle.Character.CharacterController GetCurrentCharacterController()
        {
            return _battleController.Characters[_battleController.Character];
        }

        // PORTED_RVA: 0x4a74308
        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }

            global::Assets.Core.Game.Battle.Touch.TouchController.OnSimpleTap -= OnSimpleTap;
            _hits.Clear();
            _inited = false;
            _battleController = null;
            _camera = null;
        }

        // PORTED_RVA: 0x4a74414
        public ManualEnemyTargetingController()
        {
            _characterTriggerLayerMask = global::UnityEngine.LayerMask.GetMask("CharacterTrigger");
            _hits = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Target.TargetHit>();
        }
    }
}
