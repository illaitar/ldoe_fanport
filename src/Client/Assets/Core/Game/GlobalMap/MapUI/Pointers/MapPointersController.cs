// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapUI.Pointers.MapPointersController
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap.MapUI.Pointers
{
    public class MapPointersController : ControllerBase
    {
        private const float HideNearDistance = 0.1f;

        public MapPointersContainer Container;

        private GameManager _manager;

        private GlobalMapUiContainer _uiContainer;

        private readonly Dictionary<CachedPointerController, CachedPointerController> _priorityEventNearPoints = new Dictionary<CachedPointerController, CachedPointerController>();

        private bool _inited;

        // PORTED_RVA: 0x48519a4
        public void Init(GameManager manager, GlobalMapUiContainer uiContainer)
        {
            _manager = manager;
            _uiContainer = uiContainer;
            Container.HomePointer.Init(_uiContainer.MainCanvas, _uiContainer.MapCamera);
            Container.HomePointer.Setup(_uiContainer.MapCameraDrag);
            Container.HomePointer.OnClickEvent += AnalyticsClickEvent;
            Container.PlayerPointer.Init(_uiContainer.MainCanvas, _uiContainer.MapCamera);
            Container.PlayerPointer.Setup(_uiContainer.MapCameraDrag);
            Container.PlayerPointer.OnClickEvent += AnalyticsClickEvent;
            Container.ZombiePointer.Init(uiContainer.MainCanvas, _uiContainer.MapCamera);
            Container.ZombiePointer.Setup(uiContainer.MapCameraDrag);
            Container.RaidersPointer.Init(uiContainer.MainCanvas, _uiContainer.MapCamera);
            Container.RaidersPointer.Setup(uiContainer.MapCameraDrag);
            _inited = true;
        }

        // PORTED_RVA: 0x4851bd4
        private void Update()
        {
            if (!_inited)
            {
                return;
            }
            Container.PlayerPointer.SetEnable(IsNearPoints(Container.PlayerPointer.TargetPoint, Container.HomePointer.TargetPoint));
            int num = 0;
            while (num < Container.EventPointers.Count)
            {
                CachedPointerController cachedPointerController = Container.EventPointers[num];
                if (cachedPointerController != null)
                {
                    cachedPointerController.Pointer.SetEnable(!_priorityEventNearPoints.ContainsKey(cachedPointerController));
                    num++;
                }
                else
                {
                    Container.EventPointers.RemoveAt(num);
                }
            }
        }

        // PORTED_RVA: 0x4851dc8
        private static bool IsNearPoints(Vector3 firstPoint, Vector3 secondPoint)
        {
            if (Math.Abs(firstPoint.x - secondPoint.x) <= 0.1f)
            {
                return Math.Abs(firstPoint.z - secondPoint.z) <= 0.1f;
            }
            return false;
        }

        // PORTED_RVA: 0x4851e6c
        public CachedPointerController CreateEventPointer(string poolItemId)
        {
            CachedPointerController cachedPointerController = _manager.CacheManager.Take<CachedPointerController>(CacheType.Object, poolItemId);
            cachedPointerController.Pointer.BorderRect = Container.Bounds;
            cachedPointerController.Init(_manager, _uiContainer.MainCanvas, _uiContainer.MapCamera);
            cachedPointerController.Setup(_uiContainer.MapCameraDrag);
            Container.EventPointers.Add(cachedPointerController);
            return cachedPointerController;
        }

        // PORTED_RVA: 0x4851fb0
        public CachedPointerController FollowTarget(Transform target, string poolItemId)
        {
            CachedPointerController cachedPointerController = CreateEventPointer(poolItemId);
            cachedPointerController.Follow(target);
            return cachedPointerController;
        }

        // PORTED_RVA: 0x4851fe8
        public void AddPriorityEventNearPoint(CachedPointerController target)
        {
            foreach (CachedPointerController eventPointer in Container.EventPointers)
            {
                if (IsNearPoints(eventPointer.Pointer.TargetPoint, target.Pointer.TargetPoint) && target != eventPointer)
                {
                    _priorityEventNearPoints[eventPointer] = target;
                }
            }
        }

        // PORTED_RVA: 0x4852234
        public void RemovePriorityEventNearPoint(CachedPointerController target)
        {
            HashSet<CachedPointerController> hashSet = new HashSet<CachedPointerController>(_priorityEventNearPoints.Count);
            foreach (KeyValuePair<CachedPointerController, CachedPointerController> priorityEventNearPoint in _priorityEventNearPoints)
            {
                priorityEventNearPoint.Deconstruct(out CachedPointerController key, out CachedPointerController value);
                if (value == target)
                {
                    hashSet.Add(key);
                }
            }
            foreach (CachedPointerController item in hashSet)
            {
                _priorityEventNearPoints.Remove(item);
            }
        }

        // PORTED_RVA: 0x48525b8
        public void UnfollowTarget(CachedPointerController target)
        {
            if (Container.EventPointers.Remove(target))
            {
                target.Dispose();
            }
        }

        // PORTED_RVA: 0x485263c
        public override void Dispose()
        {
            Container.HomePointer.Dispose();
            Container.PlayerPointer.Dispose();
            Container.ZombiePointer.Dispose();
            Container.RaidersPointer.Dispose();
            foreach (CachedPointerController item in Container.EventPointers.Where((CachedPointerController eventPointer) => eventPointer != null))
            {
                item.Dispose();
            }
            Container.EventPointers.Clear();
            Container.HomePointer.OnClickEvent -= AnalyticsClickEvent;
            Container.PlayerPointer.OnClickEvent -= AnalyticsClickEvent;
            _inited = false;
        }

        // PORTED_RVA: 0x4852b20
        private void AnalyticsClickEvent()
        {
            _manager.AnalyticsManager.HomePointerClick();
        }

        // PORTED_RVA: 0x4852b44
        public MapPointersController()
        {
        }
    }
}
