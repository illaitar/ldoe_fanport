// PORTED_CLASS: Assets.Core.Any.SfxInstanceController
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Any
{
    public class SfxInstanceController : MonoBehaviour
    {
        protected readonly struct SfxObject
        {
            public readonly GameObject Root;
            public readonly Transform RootTransform;
            public readonly ParticleSystem ParticleSystem;
            public readonly string PrefabId;

            // PORTED_RVA: 0x5328934
            public bool HasParticle => ParticleSystem != null;

            // PORTED_RVA: 0x5328ce0
            public SfxObject(GameObject root, Transform rootTransform, ParticleSystem particleSystem, string prefabId)
            {
                Root = root;
                RootTransform = rootTransform;
                ParticleSystem = particleSystem;
                PrefabId = prefabId;
            }
        }

        private const string _prefabPrefix = "prefab_";
        public string PrefabId;
        public Transform AttachTransform;
        public int StartDelay;
        [Space]
        public bool AutoDestruction;
        public float DestructionDelay;
        protected SfxObject? _currentSfx;
        protected float _destructionDelayTimer;
        private bool _selfDestruction;
        private float? _overriddenSfxRadius;
        private string _overriddenPrefabId;
        private Dictionary<string, SfxObject> _usedStillAliveSfxs = new Dictionary<string, SfxObject>();

        // PORTED_RVA: 0x5328838
        public bool IsPlaying => _currentSfx.HasValue && _currentSfx.Value.HasParticle && _currentSfx.Value.ParticleSystem.isPlaying;

        private void Awake()
        {
            if (!AutoDestruction || !_currentSfx.HasValue)
            {
                enabled = false;
            }
        }

        // PORTED_RVA: 0x5328994
        public virtual async void Play(Transform parentTransform = null)
        {
            if (StartDelay > 0)
            {
                await Task.Delay(StartDelay);
            }

            string prefabId = string.IsNullOrEmpty(_overriddenPrefabId) ? PrefabId : _overriddenPrefabId;
            if (!_currentSfx.HasValue || _currentSfx.Value.PrefabId != prefabId)
            {
                if (_currentSfx.HasValue && !_usedStillAliveSfxs.ContainsKey(_currentSfx.Value.PrefabId))
                {
                    _usedStillAliveSfxs.Add(_currentSfx.Value.PrefabId, _currentSfx.Value);
                }

                if (_usedStillAliveSfxs.TryGetValue(prefabId, out SfxObject existing))
                {
                    _currentSfx = existing;
                }
                else
                {
                    _currentSfx = CreateSfx(prefabId, parentTransform);
                }
            }

            if (_currentSfx.Value.HasParticle)
            {
                _currentSfx.Value.ParticleSystem.Play(true);
            }

            _destructionDelayTimer = DestructionDelay;
            if (AutoDestruction)
            {
                enabled = true;
            }
        }

        // PORTED_RVA: 0x5328a54
        protected SfxObject CreateSfx(string prefabId, Transform parentTransform = null)
        {
            GameObject prefab = GameManager.Instance.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(_prefabPrefix + prefabId);
            GameObject root = Instantiate(prefab);
            ParticleSystem ps = root.GetComponent<ParticleSystem>();
            Transform rootTransform = root.transform;
            rootTransform.SetParent(parentTransform != null ? parentTransform : AttachTransform, false);
            ApplyOverrideRadius(ps);
            return new SfxObject(root, rootTransform, ps, prefabId);
        }

        // PORTED_RVA: 0x5328d40
        public void Play(Vector3 targetPosition, Vector3 sourcePosition)
        {
            Play(null);
            _currentSfx.Value.RootTransform.position = targetPosition;
            _currentSfx.Value.RootTransform.rotation = Quaternion.LookRotation(targetPosition - sourcePosition);
        }

        // PORTED_RVA: 0x5327348
        public void Play(Vector3 targetPosition, Quaternion targetRotation, Transform parentTransform)
        {
            Play(parentTransform);
            _currentSfx.Value.RootTransform.position = targetPosition;
            _currentSfx.Value.RootTransform.rotation = targetRotation;
        }

        // PORTED_RVA: 0x5328e88
        public virtual void Update()
        {
            if (AutoDestruction && _currentSfx.HasValue)
            {
                if (_destructionDelayTimer <= 0f)
                {
                    Stop(0f);
                }
                else
                {
                    _destructionDelayTimer -= Time.deltaTime;
                }
            }
            else
            {
                enabled = false;
            }
        }

        // PORTED_RVA: 0x5328f14
        public virtual void Stop(float time = 0f)
        {
            enabled = false;
            foreach (SfxObject sfx in _usedStillAliveSfxs.Values.Where(sfx => sfx.Root != null))
            {
                Destroy(sfx.Root, time);
            }

            _usedStillAliveSfxs.Clear();
            if (_currentSfx.HasValue)
            {
                Destroy(_currentSfx.Value.Root, time);
                _currentSfx = null;
            }

            if (_selfDestruction)
            {
                Destroy(gameObject, time);
            }
        }

        // PORTED_RVA: 0x53293d0
        public void SetOverrideBloodPrefab(string prefabId)
        {
            _overriddenPrefabId = prefabId;
        }

        // PORTED_RVA: 0x53293d8
        public void SetOverrideRadius(float radius)
        {
            _overriddenSfxRadius = radius;
            ApplyOverrideRadius(_currentSfx.GetValueOrDefault().ParticleSystem);
        }

        // PORTED_RVA: 0x5328c14
        private void ApplyOverrideRadius(ParticleSystem target)
        {
            if (_overriddenSfxRadius.HasValue && target != null)
            {
                ParticleSystem.ShapeModule shape = target.shape;
                shape.radius = _overriddenSfxRadius.Value;
            }
        }

        // PORTED_RVA: 0x5329474
        public void SetSelfDestruction(bool value)
        {
            _selfDestruction = value;
        }

        // PORTED_RVA: 0x532947c
        public ParticleSystem.MainModule? GetParticleMainModule()
        {
            return _currentSfx.HasValue && _currentSfx.Value.HasParticle ? _currentSfx.Value.ParticleSystem.main : (ParticleSystem.MainModule?)null;
        }

        // PORTED_RVA: 0x53295a0
        public void SetFxDuration(float duration, bool isNeedPlay)
        {
            if (!_currentSfx.HasValue || !_currentSfx.Value.HasParticle)
            {
                return;
            }

            ParticleSystem ps = _currentSfx.Value.ParticleSystem;
            ps.Stop();
            ParticleSystem.MainModule main = ps.main;
            if (!ps.isPlaying)
            {
                main.duration = duration;
            }

            if (isNeedPlay)
            {
                ps.Play(true);
            }
        }

        // PORTED_RVA: 0x53296f4
        public void SetFxMaterial(Material material)
        {
            if (!_currentSfx.HasValue || !_currentSfx.Value.HasParticle)
            {
                return;
            }

            ParticleSystem ps = _currentSfx.Value.ParticleSystem;
            ps.Stop();
            ps.GetComponent<Renderer>().material = material;
            ps.Play(true);
        }

        // PORTED_RVA: 0x5329834
        public SfxInstanceController()
        {
        }
    }
}
