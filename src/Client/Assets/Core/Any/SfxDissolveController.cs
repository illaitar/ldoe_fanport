// PORTED_CLASS: Assets.Core.Any.SfxDissolveController
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Core.Any
{
    public class SfxDissolveController : MonoBehaviour
    {
        public GameObject GameObject;
        public Transform Transform;
        public List<Renderer> Renderers = new List<Renderer>();
        [Space]
        public float DelayTime;
        public float DissolveTime;
        public float DisableFallingShadowDelay = -1f;
        public string DissolveShaderField;
        [Space]
        public bool UsePhysics = true;
        public List<Rigidbody> Rigidbodies = new List<Rigidbody>();
        private float _elapsedTime;
        private int _shaderField;
        private MaterialPropertyBlock _materialPropertyBlock;
        private BundleLoader _loader;
        private string _loadedAddressable;
        private bool _releasedAsset;
        private bool _areRendererShadowsDisabled;

        // PORTED_RVA: 0x53254ac
        public static void Create(LoadManager loadManager, string sfxDestroyId, Transform instantiateParent, bool explode = false, Transform moveTo = null)
        {
            if (string.IsNullOrEmpty(sfxDestroyId))
            {
                return;
            }

            string addressable = "prefab_" + sfxDestroyId;
            BundleLoader loader = loadManager.GetLoader(LoaderType.Sfx);
            GameObject prefab = loader.Get<GameObject>(addressable);
            if (prefab == null)
            {
                return;
            }

            if (prefab.GetComponent<SfxDissolveController>() == null)
            {
                loader.ReleaseAsset(addressable);
                return;
            }

            SfxDissolveController controller = Instantiate(prefab, instantiateParent, false).GetComponent<SfxDissolveController>();
            controller.InitLoadedAsset(loader, addressable);
            controller.Play(explode);
            if (moveTo != null)
            {
                controller.Transform.SetParent(moveTo, true);
            }
        }

        // PORTED_RVA: 0x5325710
        public void Play(bool explode)
        {
            _elapsedTime = 0f;
            _areRendererShadowsDisabled = DisableFallingShadowDelay < 0f;
            _shaderField = Shader.PropertyToID(DissolveShaderField);
            _materialPropertyBlock = new MaterialPropertyBlock();

            if (!UsePhysics)
            {
                return;
            }

            if (explode)
            {
                foreach (Rigidbody rigidbody in Rigidbodies)
                {
                    Vector3 dir = Quaternion.Euler(0f, Transform.rotation.eulerAngles.y + Random.Range(-45, 45), 0f) * Vector3.forward;
                    int force = Random.Range(1, 5);
                    float sign = Random.value - 0.5f < 0f ? -1f : 1f;
                    rigidbody.AddForce(dir * force * sign + Vector3.up * Random.Range(1, 5), ForceMode.Impulse);
                    rigidbody.AddTorque(
                        new Vector3(Random.Range(-15f, 15f), Random.Range(-15f, 15f), Random.Range(-15f, 15f)),
                        ForceMode.Impulse);
                }
            }
            else
            {
                foreach (Rigidbody rigidbody in Rigidbodies)
                {
                    rigidbody.AddForce(Random.onUnitSphere, ForceMode.Impulse);
                    rigidbody.AddTorque(
                        new Vector3(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f)),
                        ForceMode.Impulse);
                }
            }
        }

        // PORTED_RVA: 0x5325c74
        private void Update()
        {
            _elapsedTime += Time.deltaTime;
            DisableRendererShadowCastingIfNeeded();
            if (_elapsedTime < DelayTime)
            {
                return;
            }

            float dissolveElapsed = _elapsedTime - DelayTime;
            float value = DissolveTime > 0f ? dissolveElapsed / DissolveTime : 1f;
            _materialPropertyBlock.SetFloat(_shaderField, value);
            foreach (Renderer renderer in Renderers)
            {
                renderer.SetPropertyBlock(_materialPropertyBlock);
            }

            if (dissolveElapsed >= DissolveTime)
            {
                Dispose();
            }
        }

        // PORTED_RVA: 0x5325e24
        private void DisableRendererShadowCastingIfNeeded()
        {
            if (!_areRendererShadowsDisabled && _elapsedTime >= DisableFallingShadowDelay)
            {
                foreach (Renderer renderer in Renderers)
                {
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                }

                _areRendererShadowsDisabled = true;
            }
        }

        // PORTED_RVA: 0x5325f80
        private void Dispose()
        {
            ReleaseLoadedAsset();
            Destroy(GameObject);
        }

        // PORTED_RVA: 0x532603c
        private void OnDestroy()
        {
            ReleaseLoadedAsset();
        }

        // PORTED_RVA: 0x53256e0
        private void InitLoadedAsset(BundleLoader loader, string addressable)
        {
            _loader = loader;
            _loadedAddressable = addressable;
        }

        // PORTED_RVA: 0x5325fe4
        private void ReleaseLoadedAsset()
        {
            if (!_releasedAsset && _loader != null && !string.IsNullOrEmpty(_loadedAddressable))
            {
                _loader.ReleaseAsset(_loadedAddressable);
                _releasedAsset = true;
            }
        }

        // PORTED_RVA: 0x5326040
        public SfxDissolveController()
        {
        }
    }
}
