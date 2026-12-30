// PORTED_CLASS: Assets.Core.Game.Battle.Location.MiniMap.MinimapIconController
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.MiniMap
{
    public class MinimapIconController : MonoBehaviour
    {
        public GameObject GameObject;
        public MeshFilter MeshFilter;
        [Space]
        public bool AutoInit = true;
        public bool AutoUpdate;
        public bool FixedAngle = true;
        public float Angle = 45f;
        public float Scale = 1f;
        [Space]
        public bool FixedDepth;
        public MinimapDepthLayer DepthLayer = MinimapDepthLayer.Enemy;
        public float AddDepth;
        public float InLayerShift = 0.02f;
        [Space]
        public StateGroup State;
        [Space]
        public StateUnityEvent UnityState;
        private const float DepthScale = 1f;
        private bool _inited;
        private bool _freezed;
        private bool _disabledForFreeze;
        private int _layerOrderIndex = -1;
        private static int _buzyCounter;
        private static readonly Queue<int> _freeSlots = new Queue<int>(50);
        private Transform _cachedTransform;
        private GameObject _selfGameObject;

        // PORTED_RVA: 0x4ac85ac
        public void Start()
        {
            if (AutoInit)
            {
                Init();
            }
        }

        // PORTED_RVA: 0x4ac85bc
        public void Init()
        {
            _freezed = false;
            _disabledForFreeze = false;
            _cachedTransform = transform;
            _selfGameObject = gameObject;
            _selfGameObject.TryGetComponent(out MeshFilter);
            if (!Mathf.Approximately(Scale, 0f))
            {
                _cachedTransform.localScale = Vector3.one * Scale;
            }
            if (!FixedDepth)
            {
                float offset = 0f;
                if (DepthLayer == MinimapDepthLayer.Enemy)
                {
                    _layerOrderIndex = _freeSlots.Count > 0 ? _freeSlots.Dequeue() : _buzyCounter % 50;
                    offset = _layerOrderIndex * InLayerShift;
                    _buzyCounter++;
                }
                Vector3 localPosition = _cachedTransform.localPosition;
                _cachedTransform.localPosition = new Vector3(localPosition.x, -CalculateDepth(offset), localPosition.z);
            }
            if (FixedAngle)
            {
                _cachedTransform.rotation = Quaternion.Euler(0f, Angle, 0f);
            }
            _inited = true;
            if (!AutoUpdate || !FixedAngle)
            {
                _freezed = true;
                _disabledForFreeze = true;
                enabled = false;
            }
            else if (!enabled)
            {
                enabled = true;
            }
        }

        // PORTED_RVA: 0x4ac892c
        public bool TryGetStaticLocalToWorld(in Matrix4x4 parentLocalToWorld, out Matrix4x4 localToWorld)
        {
            localToWorld = Matrix4x4.identity;
            if (!FixedDepth && DepthLayer == MinimapDepthLayer.Enemy)
            {
                return false;
            }
            Transform t = transform;
            Vector3 localPosition = t.localPosition;
            if (!FixedDepth)
            {
                localPosition.y = -CalculateDepth(0f);
            }
            Vector3 localScale = !Mathf.Approximately(Scale, 0f) ? Vector3.one * Scale : t.localScale;
            Vector3 pos = parentLocalToWorld.MultiplyPoint3x4(localPosition);
            Vector3 scale = Vector3.Scale(parentLocalToWorld.lossyScale, localScale);
            Quaternion rot = FixedAngle ? Quaternion.Euler(0f, Angle, 0f) : parentLocalToWorld.rotation * t.localRotation;
            localToWorld = Matrix4x4.TRS(pos, rot, scale);
            return true;
        }

        // PORTED_RVA: 0x4ac88f4
        private float CalculateDepth(float offset)
        {
            return (float)DepthLayer.GetHashCode() * DepthScale + AddDepth + offset;
        }

        // PORTED_RVA: 0x4ac8c8c
        public void LateUpdate()
        {
            if (!_inited || _freezed)
            {
                return;
            }
            if (!AutoUpdate || !FixedAngle)
            {
                _freezed = true;
                _disabledForFreeze = true;
                enabled = false;
                return;
            }
            _cachedTransform.rotation = Quaternion.Euler(0f, Angle, 0f);
        }

        // PORTED_RVA: 0x4ac8d0c
        public void SetState(int state)
        {
            if (!(State == null))
            {
                State.State = state;
            }
        }

        // PORTED_RVA: 0x4ac8da8
        public void SetUnityState(int state)
        {
            if (!(UnityState == null))
            {
                UnityState.State = state;
            }
        }

        // PORTED_RVA: 0x4ac8e44
        private void OnEnable()
        {
            if (_disabledForFreeze)
            {
                _disabledForFreeze = false;
                return;
            }
            if (AutoInit && _freezed)
            {
                Init();
            }
        }

        // PORTED_RVA: 0x4ac8e5c
        private void OnDisable()
        {
            if (_disabledForFreeze && gameObject.activeInHierarchy)
            {
                return;
            }
            _disabledForFreeze = false;
            ResetLayerOrder();
            if (!_freezed)
            {
                _freezed = true;
            }
        }

        // PORTED_RVA: 0x4ac8f2c
        private void OnDestroy()
        {
            ResetLayerOrder();
            if (!_freezed)
            {
                _freezed = true;
            }
        }

        // PORTED_RVA: 0x4ac8e80
        private void ResetLayerOrder()
        {
            if (_layerOrderIndex != -1)
            {
                _freeSlots.Enqueue(_layerOrderIndex);
                _layerOrderIndex = -1;
                _buzyCounter--;
            }
        }

        // PORTED_RVA: 0x4ac8f50
        public void Copy(MinimapIconController copy)
        {
            if (copy != null)
            {
                GameObject = copy.GameObject;
                MeshFilter = copy.MeshFilter;
                AutoInit = copy.AutoInit;
                AutoUpdate = copy.AutoUpdate;
                FixedAngle = copy.FixedAngle;
                Angle = copy.Angle;
                Scale = copy.Scale;
                FixedDepth = copy.FixedDepth;
                DepthLayer = copy.DepthLayer;
                AddDepth = copy.AddDepth;
                InLayerShift = copy.InLayerShift;
            }
        }

        // PORTED_RVA: 0x4ac9018
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _buzyCounter = 0;
            _freeSlots.Clear();
        }

        // PORTED_RVA: 0x4ac9094
        public MinimapIconController()
        {
        }
    }
}
