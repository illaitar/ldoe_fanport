// PORTED_CLASS: Assets.Core.Game.Battle.Transport.TransportMotionSfxController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    public sealed class TransportMotionSfxController : global::System.IDisposable
    {
        private readonly struct SfxInfo
        {
            public readonly global::UnityEngine.ParticleSystem RootSfx;
            public readonly global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.ParticleSystem, float>> ChildrenSfx;

            // PORTED_RVA: 0x4a57574
            public SfxInfo(global::UnityEngine.ParticleSystem rootSfx, global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.ParticleSystem, float>> childrenSfx)
            {
                RootSfx = rootSfx;
                ChildrenSfx = childrenSfx;
            }
        }

        private readonly global::Assets.Core.Manager.LoadManager _loadManager;
        private readonly global::Assets.Core.Models.Transport.TransportModel _transportModel;
        private readonly global::Assets.Core.Models.Resources.IResource _motorTorqueResource;
        private readonly global::UnityEngine.Transform _rootTransform;
        private readonly global::Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.DynamicTransportPhysicsController _dynamicPhysicsController;
        private readonly global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Transport.TransportMotionSfxController.SfxInfo> _cachedSfxs;
        private readonly global::System.Collections.Generic.HashSet<string> _needToBePlayingDynamicSfxIds;
        private readonly global::System.Collections.Generic.HashSet<string> _playingDynamicSfxIds;
        private readonly global::System.Collections.Generic.HashSet<global::UnityEngine.ParticleSystem> _playingStaticSfxs;
        private global::Assets.Core.Models.Transport.SurfaceDescription _lastSurface;
        private global::UnityEngine.Transform _particlesTransform;

        // PORTED_RVA: 0x4a541f0
        public TransportMotionSfxController(global::Assets.Core.Manager.LoadManager loadManager, global::Assets.Core.Models.Transport.TransportModel transportModel, global::UnityEngine.Transform rootTransform, global::Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.DynamicTransportPhysicsController dynamicPhysicsController = default)
        {
            _loadManager = loadManager;
            _transportModel = transportModel;
            _motorTorqueResource = _transportModel.Resources["motor_torque"];
            _rootTransform = rootTransform;
            _dynamicPhysicsController = dynamicPhysicsController;

            global::Assets.Core.Models.Transport.SurfaceDescription surface = transportModel.SurfaceDescription;
            int capacity = surface != null && surface.TransportMotionSfxs.TryGetValue(transportModel.Id, out global::Assets.Core.Models.Transport.TransportMotionSfxDescription sfxDescr)
                ? sfxDescr.SfxPool.Count
                : 0;

            _cachedSfxs = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Transport.TransportMotionSfxController.SfxInfo>(capacity);
            _needToBePlayingDynamicSfxIds = new global::System.Collections.Generic.HashSet<string>(capacity);
            _playingDynamicSfxIds = new global::System.Collections.Generic.HashSet<string>(capacity);
            _playingStaticSfxs = new global::System.Collections.Generic.HashSet<global::UnityEngine.ParticleSystem>(capacity);
        }

        // PORTED_RVA: 0x4a544f8
        public void Update()
        {
            global::Assets.Core.Models.Transport.SurfaceDescription surface = _transportModel.SurfaceDescription;
            if (surface != _lastSurface)
            {
                RefreshStaticSfx(surface);
                _lastSurface = surface;
            }

            RefreshDynamicSfx(surface);
        }

        // PORTED_RVA: 0x4a56144
        private void RefreshStaticSfx(global::Assets.Core.Models.Transport.SurfaceDescription surface)
        {
            foreach (global::UnityEngine.ParticleSystem ps in _playingStaticSfxs)
            {
                ps.Stop();
            }

            _playingStaticSfxs.Clear();
            if (surface == null || !surface.TransportMotionSfxs.TryGetValue(_transportModel.Id, out global::Assets.Core.Models.Transport.TransportMotionSfxDescription sfxDescr))
            {
                return;
            }

            string paintPattern = _transportModel.PaintPattern;
            global::System.Collections.Generic.HashSet<string> sfxIds;
            if (paintPattern != _transportModel.TransportDescription.DefaultPaintPattern
                && sfxDescr.StaticSfxGroup.OverrideByPaintPattern.TryGetValue(paintPattern, out global::System.Collections.Generic.HashSet<string> overrideIds))
            {
                sfxIds = overrideIds;
            }
            else
            {
                sfxIds = sfxDescr.StaticSfxGroup.Default;
            }

            foreach (string sfxId in sfxIds)
            {
                global::UnityEngine.ParticleSystem rootSfx = GetOrCreateSfx(sfxId, sfxDescr.SfxPool[sfxId]).RootSfx;
                rootSfx.Play();
                _playingStaticSfxs.Add(rootSfx);
            }
        }

        // PORTED_RVA: 0x4a56518
        private void RefreshDynamicSfx(global::Assets.Core.Models.Transport.SurfaceDescription surface)
        {
            _needToBePlayingDynamicSfxIds.Clear();
            if (surface != null && surface.TransportMotionSfxs.TryGetValue(_transportModel.Id, out global::Assets.Core.Models.Transport.TransportMotionSfxDescription sfxDescr))
            {
                (bool? forward, bool? turnLeft, float torqueFactor) = GetMotionTypeInfo();
                string paintPattern = _transportModel.PaintPattern != _transportModel.TransportDescription.DefaultPaintPattern
                    ? _transportModel.PaintPattern
                    : null;
                sfxDescr.FillSfxIdsByMotionType(_needToBePlayingDynamicSfxIds, paintPattern, forward, turnLeft);

                foreach (string sfxId in _playingDynamicSfxIds)
                {
                    if (!_needToBePlayingDynamicSfxIds.Contains(sfxId))
                    {
                        _cachedSfxs[sfxId].RootSfx.Stop();
                    }
                }

                foreach (string sfxId in _needToBePlayingDynamicSfxIds)
                {
                    global::Assets.Core.Models.Transport.TransportSfxPoolItemDescription itemDescr = sfxDescr.SfxPool[sfxId];
                    SfxInfo sfxInfo = GetOrCreateSfx(sfxId, itemDescr);
                    if (!_playingDynamicSfxIds.Contains(sfxId))
                    {
                        sfxInfo.RootSfx.Play();
                    }

                    float additive = itemDescr.OverridenEmitAdditiveFactor ?? sfxDescr.EmitAdditiveFactor;
                    float multiplicative = itemDescr.OverridenEmitMultiplicativeFactor ?? sfxDescr.EmitMultiplicativeFactor;
                    foreach (global::System.ValueTuple<global::UnityEngine.ParticleSystem, float> child in sfxInfo.ChildrenSfx)
                    {
                        global::UnityEngine.ParticleSystem.EmissionModule emission = child.Item1.emission;
                        emission.rateOverDistanceMultiplier = (multiplicative * torqueFactor + 1f) * (additive * torqueFactor + child.Item2);
                    }
                }
            }
            else
            {
                foreach (string sfxId in _playingDynamicSfxIds)
                {
                    _cachedSfxs[sfxId].RootSfx.Stop();
                }
            }

            _playingDynamicSfxIds.Clear();
            _playingDynamicSfxIds.UnionWith(_needToBePlayingDynamicSfxIds);

            // PORTED_RVA: 0x4a571dc
            global::System.ValueTuple<bool?, bool?, float> GetMotionTypeInfo()
            {
                if (_dynamicPhysicsController == null)
                {
                    return new global::System.ValueTuple<bool?, bool?, float>(null, null, 0f);
                }

                float currentSpeed = _dynamicPhysicsController.CurrentSpeed;
                float angularSpeedY = _dynamicPhysicsController.AngularSpeedY;
                bool? forward = global::UnityEngine.Mathf.Abs(currentSpeed) > 0.1f ? currentSpeed > 0f : (bool?)null;
                bool? turnLeft = global::UnityEngine.Mathf.Abs(angularSpeedY) > 0.1f ? angularSpeedY < 0f : (bool?)null;
                float maxAbsTorque = _transportModel.DynamicParameters.GetMaxAbsTorque();
                float motorTorque = (float)_motorTorqueResource.GetAmount();
                float torqueFactor = motorTorque > 0f ? global::UnityEngine.Mathf.Min(maxAbsTorque / motorTorque, 1f) : 0f;
                return new global::System.ValueTuple<bool?, bool?, float>(forward, turnLeft, torqueFactor);
            }
        }

        // PORTED_RVA: 0x4a56c24
        private global::Assets.Core.Game.Battle.Transport.TransportMotionSfxController.SfxInfo GetOrCreateSfx(string sfxId, global::Assets.Core.Models.Transport.TransportSfxPoolItemDescription sfxDescription)
        {
            if (_cachedSfxs.TryGetValue(sfxId, out SfxInfo info))
            {
                return info;
            }

            global::Assets.Core.Any.Addressable.BundleLoader loader = _loadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Sfx);
            global::UnityEngine.GameObject prefab = loader.Get<global::UnityEngine.GameObject>(sfxDescription.Addressable);
            global::UnityEngine.GameObject instance = global::UnityEngine.Object.Instantiate(prefab, GetOrCreateParentTransform());
            global::UnityEngine.Transform transform = instance.transform;
            instance.name = sfxId;
            transform.localPosition = sfxDescription.Position;
            transform.localEulerAngles = sfxDescription.Rotation;

            global::UnityEngine.ParticleSystem rootSfx = instance.GetComponent<global::UnityEngine.ParticleSystem>();
            global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.ParticleSystem, float>> childrenSfx =
                new global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.ParticleSystem, float>>(transform.childCount);

            foreach (global::UnityEngine.Transform child in instance.transform)
            {
                if (child.TryGetComponent(out global::UnityEngine.ParticleSystem ps))
                {
                    childrenSfx.Add(new global::System.ValueTuple<global::UnityEngine.ParticleSystem, float>(ps, ps.emission.rateOverDistanceMultiplier));
                }
            }

            info = new SfxInfo(rootSfx, childrenSfx);
            _cachedSfxs.Add(sfxId, info);
            return info;

            // PORTED_RVA: 0x4a57474
            global::UnityEngine.Transform GetOrCreateParentTransform()
            {
                if (_particlesTransform == null)
                {
                    global::UnityEngine.GameObject root = new global::UnityEngine.GameObject();
                    root.name = "MotionSfxsRoot";
                    root.transform.SetParent(_rootTransform, false);
                    _particlesTransform = root.transform;
                }

                return _particlesTransform;
            }
        }

        // PORTED_RVA: 0x4a54b18
        public void Dispose()
        {
            if (_particlesTransform != null)
            {
                global::UnityEngine.Object.Destroy(_particlesTransform.gameObject);
            }

            _particlesTransform = null;
        }
    }
}
