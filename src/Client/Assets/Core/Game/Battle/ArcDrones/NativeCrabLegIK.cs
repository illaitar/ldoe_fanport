using UnityEngine;

namespace Assets.Core.Game.Battle.ArcDrones
{
    public static class NativeCrabLegIK
    {
        public struct Solution
        {
            public float CoxaYawDeg;
            public float FemurPitchDeg;
            public float TibiaPitchDeg;
            public bool Reached;
        }

        public static Solution Solve3DOF(Vector3 hipLocal, Vector3 targetLocal, float l1, float l2)
        {
            Vector3 delta = targetLocal - hipLocal;
            float r = Mathf.Sqrt(delta.x * delta.x + delta.z * delta.z);
            float h = delta.y;

            float yawRad = r > 1e-5f ? Mathf.Atan2(delta.x, delta.z) : 0f;
            float rawDist = Mathf.Sqrt(r * r + h * h);
            float minDist = Mathf.Abs(l1 - l2) + 0.01f;
            float maxDist = (l1 + l2) - 0.005f;
            float d = Mathf.Clamp(rawDist, minDist, maxDist);

            float alpha = Mathf.Atan2(h, Mathf.Max(r, 1e-5f));
            float cosBeta = (l1 * l1 + d * d - l2 * l2) / (2f * l1 * d);
            float beta = Mathf.Acos(Mathf.Clamp(cosBeta, -1f, 1f));
            float femurPitch = alpha + beta;

            float cosGamma = (l1 * l1 + l2 * l2 - d * d) / (2f * l1 * l2);
            float gamma = Mathf.Acos(Mathf.Clamp(cosGamma, -1f, 1f));
            float tibiaPitch = -(Mathf.PI - gamma);

            return new Solution
            {
                CoxaYawDeg = yawRad * Mathf.Rad2Deg,
                FemurPitchDeg = femurPitch * Mathf.Rad2Deg,
                TibiaPitchDeg = tibiaPitch * Mathf.Rad2Deg,
                Reached = rawDist >= minDist && rawDist <= maxDist
            };
        }

        public static void Apply(Transform coxa, Transform femur, Transform tibia, Solution sol)
        {
            if (coxa != null) coxa.localRotation = Quaternion.Euler(0f, sol.CoxaYawDeg, 0f);
            if (femur != null) femur.localRotation = Quaternion.Euler(-sol.FemurPitchDeg, 0f, 0f);
            if (tibia != null) tibia.localRotation = Quaternion.Euler(-sol.TibiaPitchDeg, 0f, 0f);
        }
    }
}
