// PORTED_CLASS: Client.Manager.NavMeshLinkStorage.NavMeshBridgeObject
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.Pool;

namespace Client.Manager.NavMeshLinkStorage
{
    public class NavMeshBridgeObject : MonoBehaviour
    {
        private NavMeshLink[] _navMeshLinks;
        private Vector3 _localCenter;
        private Transform _cashedTransform;

        // PORTED_RVA: 0x4ea5d60
        // PORTED_RVA: 0x4ea5d6c
        public Vector3 Center { get; private set; }

        // PORTED_RVA: 0x4ea5d78
        // PORTED_RVA: 0x4ea5d80
        public float SqrRadius { get; private set; }

        // PORTED_RVA: 0x4ea5d88
        private void Awake()
        {
            _navMeshLinks = GetComponentsInChildren<NavMeshLink>();
            _cashedTransform = transform;
            CalculateLocalCenterAndSqrRadius();
        }

        // PORTED_RVA: 0x4ea6640
        private void OnDestroy()
        {
            _navMeshLinks = null;
        }

        // PORTED_RVA: 0x4ea664c
        private void OnEnable()
        {
            NavMeshBridgeStorage.Register(this);
        }

        // PORTED_RVA: 0x4ea6720
        private void OnDisable()
        {
            NavMeshBridgeStorage.UnRegister(this);
        }

        // PORTED_RVA: 0x4ea67f4
        private void LateUpdate()
        {
            if (!transform.hasChanged)
            {
                return;
            }

            AlignLinksToNavMesh();
            UpdateLinks();
            RecalculateGlobalCenter();
            transform.hasChanged = false;
        }

        // PORTED_RVA: 0x4ea5e04
        private void CalculateLocalCenterAndSqrRadius()
        {
            if (_navMeshLinks == null || _navMeshLinks.Length == 0)
            {
                _localCenter = Vector3.zero;
                SqrRadius = 0f;
                return;
            }

            using (CollectionPool<List<Vector3>, Vector3>.Get(out List<Vector3> points))
            {
                foreach (NavMeshLink link in _navMeshLinks)
                {
                    Vector3 localPosition = link.transform.localPosition;
                    Vector3 start = localPosition + link.startPoint;
                    Vector3 end = localPosition + link.endPoint;
                    Vector3 normalized = (end - start).normalized;
                    Vector3 side = Vector3.Cross(normalized, Vector3.up).normalized * link.width * 0.5f;
                    points.Add(start + side);
                    points.Add(start - side);
                    points.Add(end + side);
                    points.Add(end - side);
                }

                _localCenter = Vector3.zero;
                foreach (Vector3 point in points)
                {
                    _localCenter += point;
                }
                _localCenter /= points.Count;

                SqrRadius = 0f;
                foreach (Vector3 point in points)
                {
                    float sqrMagnitude = (_localCenter - point).sqrMagnitude;
                    if (sqrMagnitude > SqrRadius)
                    {
                        SqrRadius = sqrMagnitude;
                    }
                }
            }
        }

        // PORTED_RVA: 0x4ea6858
        private void AlignLinksToNavMesh()
        {
            _cashedTransform.rotation = Quaternion.Euler(0f, _cashedTransform.eulerAngles.y, 0f);
        }

        // PORTED_RVA: 0x4ea68bc
        private void UpdateLinks()
        {
            foreach (NavMeshLink link in _navMeshLinks)
            {
                link.UpdateLink();
            }
        }

        // PORTED_RVA: 0x4ea691c
        private void RecalculateGlobalCenter()
        {
            Center = transform.TransformPoint(_localCenter);
        }

        // PORTED_RVA: 0x4ea6954
        public NavMeshBridgeObject()
        {
        }
    }
}
