// PORTED_CLASS: Assets.Core.Any.SfxFishController
using System.Collections.Generic;
using Assets.Core.Game;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Any
{
    public class SfxFishController : ControllerBase
    {
        public Transform FishParent;
        public bool DrawGizmos;
        public float Depth = -1f;
        public float DepthRange = 1f;
        public List<SfxFishWaypoint> Waypoints = new List<SfxFishWaypoint>();
        private readonly List<FishPoolItemController> _fishes = new List<FishPoolItemController>();
        private readonly Dictionary<string, int> _fishIds = new Dictionary<string, int>();
        private GameManager _manager;
        private int oldFishCount;
        private int _allFishCount;

        // PORTED_RVA: 0x5327520
        public void Init(GameManager manager)
        {
            if (!InitedController)
            {
                _manager = manager;
                CallInited();
            }
        }

        // PORTED_RVA: 0x532754c
        private void AddFish(string fishId, bool isMobile)
        {
            FishPoolItemController fish = _manager.CacheManager.Take<FishPoolItemController>(CacheType.Object, fishId);
            fish.CachedTransform.SetParent(Waypoints[Random.Range(0, Waypoints.Count)].Transform, false);
            fish.Init(_manager, Waypoints, fishId, isMobile);
            fish.AnimateShow();
            _fishes.Add(fish);
            if (_fishIds.ContainsKey(fishId))
            {
                _fishIds[fishId]++;
            }
            else
            {
                _fishIds[fishId] = 1;
            }
        }

        // PORTED_RVA: 0x5327764
        public void FixedUpdate()
        {
            foreach (FishPoolItemController fish in _fishes)
            {
                fish.FishView.FixedUpdate();
            }
        }

        // PORTED_RVA: 0x53278a0
        public void Update()
        {
            foreach (FishPoolItemController fish in _fishes)
            {
                fish.FishView.Update(Waypoints);
            }
        }

        // PORTED_RVA: 0x53279e8
        public void SetAliveFishCount(List<FishData> fishes)
        {
            Dictionary<string, bool> mobileByFish = new Dictionary<string, bool>();
            foreach (FishData fishData in fishes)
            {
                if (!mobileByFish.ContainsKey(fishData.PoolItemId))
                {
                    mobileByFish.Add(fishData.PoolItemId, fishData.IsMobile);
                }
            }

            Dictionary<string, int> targetCounts = new Dictionary<string, int>();
            int totalCount = fishes.Count;
            foreach (FishData fishData in fishes)
            {
                if (targetCounts.ContainsKey(fishData.PoolItemId))
                {
                    targetCounts[fishData.PoolItemId]++;
                }
                else
                {
                    targetCounts[fishData.PoolItemId] = 1;
                }
            }

            foreach (string existingId in _fishIds.Keys)
            {
                if (!targetCounts.ContainsKey(existingId))
                {
                    targetCounts[existingId] = 0;
                }
            }

            Dictionary<string, int> snapshot = new Dictionary<string, int>(targetCounts);
            int maxCount = totalCount > 7 ? 8 : totalCount;
            foreach (string key in snapshot.Keys)
            {
                targetCounts[key] = Mathf.CeilToInt((float)snapshot[key] / totalCount * maxCount);
            }

            foreach (string key in targetCounts.Keys)
            {
                int newCount = targetCounts[key];
                oldFishCount = _fishIds.ContainsKey(key) ? _fishIds[key] : 0;
                if (_fishIds.ContainsKey(key) && newCount <= oldFishCount)
                {
                    if (newCount < oldFishCount)
                    {
                        for (int i = newCount; i < oldFishCount && _allFishCount > 0; i++)
                        {
                            KillAndHideFish(key);
                            _allFishCount--;
                        }
                    }
                }
                else if (newCount > oldFishCount)
                {
                    for (int i = oldFishCount; i < newCount; i++)
                    {
                        AddFish(key, mobileByFish[key]);
                        _allFishCount++;
                    }
                }
            }
        }

        // PORTED_RVA: 0x53282c0
        private void KillAndHideFish(string fishId)
        {
            for (int i = 0; i < _fishes.Count; i++)
            {
                if (_fishes[i].FishId == fishId)
                {
                    _fishes[i].AnimateHide();
                    if (_fishIds.ContainsKey(fishId))
                    {
                        _fishIds[fishId]--;
                        if (_fishIds[fishId] <= 0)
                        {
                            _fishIds.Remove(fishId);
                        }
                    }

                    _fishes.RemoveAt(i);
                    return;
                }
            }
        }

        // PORTED_RVA: 0x532846c
        public void SetDeadFishCount(List<FishData> fish)
        {
            SetAliveFishCount(fish);
            for (int i = 0; i < _fishes.Count; i++)
            {
                _fishes[i].FishView.DeathAnimation();
            }
        }

        // PORTED_RVA: 0x532850c
        public void Feed()
        {
            foreach (FishPoolItemController fish in _fishes)
            {
                fish.FishView.Feed();
            }
        }

        // PORTED_RVA: 0x5328650
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            for (int i = 0; i < _fishes.Count; i++)
            {
                _fishes[i].Dispose();
            }

            CallDisposed();
        }

        // PORTED_RVA: 0x53286fc
        public SfxFishController()
        {
        }
    }
}
