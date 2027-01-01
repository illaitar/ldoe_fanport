using UnityEngine;

namespace Ldoe.Runtime.Animation
{
    /// <summary>
    /// Second-order spring dynamics (t3ssel8r: "Giving Personality to Procedural Animations using Math").
    /// Solves y + k1*y' + k2*y'' = x + k3*x' using unconditionally stable semi-implicit Euler integration.
    /// Zero heap allocations (value-type struct).
    /// </summary>
    public struct SecondOrderFloat
    {
        private float _xp;
        private float _y;
        private float _yd;
        private float _k1;
        private float _k2;
        private float _k3;

        public float Value => _y;
        public float Velocity => _yd;

        public SecondOrderFloat(float f, float z, float r, float x0 = 0f)
        {
            _xp = x0;
            _y = x0;
            _yd = 0f;
            _k1 = 0f;
            _k2 = 0f;
            _k3 = 0f;
            Configure(f, z, r);
        }

        public void Configure(float f, float z, float r)
        {
            float safeF = Mathf.Max(0.05f, f);
            float safeZ = Mathf.Max(0f, z);
            float piF = Mathf.PI * safeF;
            _k1 = safeZ / piF;
            _k2 = 1f / (4f * piF * piF);
            _k3 = (r * safeZ) / (2f * piF);
        }

        public void Reset(float x0)
        {
            _xp = x0;
            _y = x0;
            _yd = 0f;
        }

        public void AddImpulse(float velocityDelta)
        {
            _yd += velocityDelta;
        }

        public float Update(float dt, float x)
        {
            if (dt <= 1e-5f) return _y;
            float clampedDt = Mathf.Min(dt, 0.05f);
            float xd = (x - _xp) / clampedDt;
            _xp = x;

            float k2Stable = Mathf.Max(_k2, clampedDt * clampedDt * 0.5f + clampedDt * _k1 * 0.5f, clampedDt * _k1);
            _y += clampedDt * _yd;
            _yd += clampedDt * (x + _k3 * xd - _y - _k1 * _yd) / k2Stable;
            return _y;
        }
    }

    /// <summary>
    /// 3D vector second-order dynamics solver with unconditional stability clamp (zero allocations).
    /// </summary>
    public struct SecondOrderVec3
    {
        private Vector3 _xp;
        private Vector3 _y;
        private Vector3 _yd;
        private float _k1;
        private float _k2;
        private float _k3;

        public Vector3 Value => _y;
        public Vector3 Velocity => _yd;

        public SecondOrderVec3(float f, float z, float r, Vector3 x0)
        {
            _xp = x0;
            _y = x0;
            _yd = Vector3.zero;
            _k1 = 0f;
            _k2 = 0f;
            _k3 = 0f;
            Configure(f, z, r);
        }

        public void Configure(float f, float z, float r)
        {
            float safeF = Mathf.Max(0.05f, f);
            float safeZ = Mathf.Max(0f, z);
            float piF = Mathf.PI * safeF;
            _k1 = safeZ / piF;
            _k2 = 1f / (4f * piF * piF);
            _k3 = (r * safeZ) / (2f * piF);
        }

        public void Reset(Vector3 x0)
        {
            _xp = x0;
            _y = x0;
            _yd = Vector3.zero;
        }

        public void AddImpulse(Vector3 velocityDelta)
        {
            _yd += velocityDelta;
        }

        public Vector3 Update(float dt, Vector3 x)
        {
            if (dt <= 1e-5f) return _y;
            float clampedDt = Mathf.Min(dt, 0.05f);
            Vector3 xd = (x - _xp) / clampedDt;
            _xp = x;

            float k2Stable = Mathf.Max(_k2, clampedDt * clampedDt * 0.5f + clampedDt * _k1 * 0.5f, clampedDt * _k1);
            _y += clampedDt * _yd;
            _yd += clampedDt * (x + _k3 * xd - _y - _k1 * _yd) / k2Stable;
            return _y;
        }
    }
}
