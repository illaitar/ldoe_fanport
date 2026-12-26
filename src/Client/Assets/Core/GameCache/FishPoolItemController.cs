// PORTED_CLASS: Assets.Core.GameCache.FishPoolItemController
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.GameCache
{
    public class FishPoolItemController : PoolItemController
    {
        public SfxFishContainer Container;
        private MaterialPropertyBlock _materialPropertyBlock;
        private string _fishId;
        private string _alphaArgument;

        // PORTED_RVA: 0x5b521b0
        public SfxFish FishView { get; private set; }

        // PORTED_RVA: 0x5b521c0
        public string FishId => _fishId;

        // PORTED_RVA: 0x5b521c8
        public void Init(GameManager manager, List<SfxFishWaypoint> waypoints, string fishId, bool isMobile)
        {
            _fishId = fishId;
            InnerInit(manager.CacheManager);
            FishView = new SfxFish(manager, Container, waypoints, isMobile, -1f, 0.25f);
            CachedGo.SetSafeActive(true);
            _materialPropertyBlock = new MaterialPropertyBlock();
            Container.Renderer.GetPropertyBlock(_materialPropertyBlock);
            _alphaArgument = "_Alpha";
            _materialPropertyBlock.SetFloat(_alphaArgument, 1f);
            Container.Renderer.SetPropertyBlock(_materialPropertyBlock);
        }

        // PORTED_RVA: 0x5b5235c
        public override void Dispose()
        {
            FishView?.Dispose();
            FishView = null;
            CachedGo.SetSafeActive(false);
            CachedTransform.SetParent(null, false);
            Container.Animator.Rebind();
            base.Dispose();
        }

        // PORTED_RVA: 0x5b52504
        public void AnimateHide()
        {
            StartCoroutine(DestroyAnimation());
        }

        // PORTED_RVA: 0x5b52590
        public void AnimateShow()
        {
            StartCoroutine(AppearsAnimation());
        }

        // PORTED_RVA: 0x5b525b0
        private IEnumerator AppearsAnimation()
        {
            float num = 0f;
            float num2 = 1f;
            while (num < num2)
            {
                num += Time.deltaTime;
                _materialPropertyBlock.SetFloat(_alphaArgument, num / num2);
                Container.Renderer.SetPropertyBlock(_materialPropertyBlock);
                yield return new WaitForEndOfFrame();
            }
        }

        // PORTED_RVA: 0x5b52524
        private IEnumerator DestroyAnimation()
        {
            float num = 0f;
            float num2 = 2f;
            while (num < num2)
            {
                num += Time.deltaTime;
                _materialPropertyBlock.SetFloat(_alphaArgument, 1f - num / num2);
                Container.Renderer.SetPropertyBlock(_materialPropertyBlock);
                Container.Rigidbody.AddForce(-Vector3.up);
                yield return new WaitForEndOfFrame();
            }
            Dispose();
        }

        // PORTED_RVA: 0x5b5266c
        public FishPoolItemController()
        {
        }
    }
}
