// PORTED_CLASS: LocalPackages.Producer.Tasks.NavMeshCompletePath
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using UnityEngine;
using UnityEngine.AI;

namespace LocalPackages.Producer.Tasks
{
    public sealed class NavMeshCompletePath
    {
        private const float EndToleranceSquared = 0.25f;
        private readonly NavMeshPath _path;
        private Vector3[] _corners;

        // PORTED_RVA: 0x479d464
        public Vector3[] Corners => _corners;

        // PORTED_RVA: 0x479d46c
        // PORTED_RVA: 0x479d474
        public int CornerCount { get; private set; }

        // PORTED_RVA: 0x4793704
        public NavMeshCompletePath()
        {
            _path = new NavMeshPath();
            _corners = new Vector3[16];
        }

        // PORTED_RVA: 0x47934dc
        public bool TryBuild(Vector3 source, Vector3 destination, int areaMask)
        {
            CornerCount = 0;
            if (!NavMesh.CalculatePath(source, destination, areaMask, _path))
            {
                return false;
            }

            if (_path.status != NavMeshPathStatus.PathComplete)
            {
                return false;
            }

            int count = _path.GetCornersNonAlloc(_corners);
            while (count >= _corners.Length)
            {
                Array.Resize(ref _corners, _corners.Length * 2);
                count = _path.GetCornersNonAlloc(_corners);
            }

            if (count == 0)
            {
                return false;
            }

            Vector3 end = _corners[count - 1];
            float dx = end.x - destination.x;
            float dz = end.z - destination.z;
            if (dx * dx + dz * dz > EndToleranceSquared)
            {
                return false;
            }

            CornerCount = count;
            return true;
        }
    }
}
