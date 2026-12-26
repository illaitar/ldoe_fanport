// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.MinimapIconMarkContainer
using System.Collections;
using Assets.Core.Any;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class MinimapIconMarkContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        [Space]
        public MeshRenderer MeshRenderer;
        public FreezeTransform FreezeTransform;
        [Space]
        public float DurationAppear;
        public float DurationDisappear;
        private Color _color;
        private MaterialPropertyBlock _materialPropertyBlock;
        private Vector3 _size;

        // PORTED_RVA: 0x4aeef60
        public void Init()
        {
            _materialPropertyBlock = new MaterialPropertyBlock();
            _size = Root.transform.localScale;
        }

        // PORTED_RVA: 0x4aeeff0
        public void Show()
        {
            FreezeTransform.Transform.localPosition = Vector3.zero;
            Root.SetSafeActive(true);
            FreezeTransform.FreezePosition = true;
            _color = MeshRenderer.material.GetColor("_TintColor");
            _color.a = 0f;
            StopAllCoroutines();
            StartCoroutine(AddAlpha(_materialPropertyBlock));
        }

        // PORTED_RVA: 0x4aef180
        public void Hide()
        {
            _color = MeshRenderer.material.GetColor("_TintColor");
            _color.a = 1f;
            StopAllCoroutines();
            StartCoroutine(ReduceAlpha(_materialPropertyBlock));
        }

        // PORTED_RVA: 0x4aef2a0
        public void Dispose()
        {
            Destroy(gameObject);
        }

        // PORTED_RVA: 0x4aef0f8
        private IEnumerator AddAlpha(MaterialPropertyBlock mpb)
        {
            Root.transform.localScale = _size;
            float elapsed = 0f;
            while (_color.a < 1f)
            {
                Root.transform.localScale *= 1.07f;
                _color.a = Mathf.Clamp01(elapsed / DurationAppear);
                elapsed += Time.deltaTime;
                mpb.SetColor("_TintColor", _color);
                MeshRenderer.SetPropertyBlock(mpb);
                yield return new WaitForEndOfFrame();
            }
        }

        // PORTED_RVA: 0x4aef218
        private IEnumerator ReduceAlpha(MaterialPropertyBlock mpb)
        {
            float elapsed = 0f;
            while (_color.a > 0f)
            {
                _color.a = Mathf.Clamp01(1f - elapsed / DurationDisappear);
                elapsed += Time.deltaTime;
                mpb.SetColor("_TintColor", _color);
                MeshRenderer.SetPropertyBlock(mpb);
                yield return new WaitForEndOfFrame();
            }
            Root.SetSafeActive(false);
            FreezeTransform.FreezePosition = false;
            FreezeTransform.Transform.localPosition = Vector3.zero;
        }

        // PORTED_RVA: 0x4aef2f8
        public MinimapIconMarkContainer()
        {
            DurationAppear = 0.3f;
            DurationDisappear = 0.6f;
        }
    }
}
