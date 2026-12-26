// PORTED_CLASS: Assets.Core.Game.Battle.LootObjects.LootChestProgressBarController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Models.TsNow;
using UnityEngine;

namespace Assets.Core.Game.Battle.LootObjects
{
    public class LootChestProgressBarController : PoolItemController
    {
        public LootChestProgressBarContainer Container;
        private ITsNow _tsNow;
        private bool _started;
        private double _elapsedTime;
        private double _duration;
        private double _lastTs;
        private bool _isAutoDispose;

        // PORTED_RVA: 0x4a80f28
        public bool IsPlaing
        {
            get => _started;
        }

        // PORTED_RVA: 0x4a81308
        public bool IsAutoDispose
        {
            set => _isAutoDispose = value;
        }

        // PORTED_RVA: 0x4a80f30
        public void Init(IObjectsCacheManager cacheManager, ITsNow tsNow, Canvas canvas, Camera targetCamera)
        {
            InnerInit(cacheManager);
            _tsNow = tsNow;
            Container.FollowUi.Init(canvas, targetCamera);
        }

        // PORTED_RVA: 0x4a80f94
        public void Show(IFollowTarget target, double duration, float scale, Vector3 offset)
        {
            _duration = duration;
            _started = true;
            _elapsedTime = 0.0;
            _lastTs = _tsNow.Now;
            var localScale = Container.RootTransform.localScale;
            localScale.x = scale;
            Container.RootTransform.localScale = localScale;
            Container.RootTransform.localPosition = offset;
            Container.Root.SetActive(true);
            Container.FollowUi.Follow(target);
        }

        // PORTED_RVA: 0x4a810f8
        private void Update()
        {
            if (!_started)
            {
                return;
            }
            double now = _tsNow.Now;
            _elapsedTime = Math.Min(_elapsedTime + (now - _lastTs), _duration);
            _lastTs = now;
            float fillAmount = (float)(_elapsedTime / _duration);
            Container.ProgressBarImage.fillAmount = fillAmount;
            if (fillAmount >= 1f && _isAutoDispose)
            {
                Dispose();
            }
        }

        // PORTED_RVA: 0x4a8125c
        public override void Prepare()
        {
            _started = false;
            _duration = 0.0;
            _lastTs = 0.0;
            _elapsedTime = 0.0;
            Container.FollowUi.StopFollow();
            Container.Root.SetActive(false);
            Container.ProgressBarImage.fillAmount = 0f;
            base.Prepare();
        }

        // PORTED_RVA: 0x4a812d4
        public override void Dispose()
        {
            base.Dispose();
            Container.FollowUi.Dispose();
        }

        // PORTED_RVA: 0x4a81310
        public LootChestProgressBarController()
        {
            _isAutoDispose = true;
        }
    }
}
