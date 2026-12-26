// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.HighDeltaImpulseCutter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public class HighDeltaImpulseCutter : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Rigidbody Rigidbody;
        public float ImpulseDeltaTrigger;
        public float AngularDeltaTrigger;
        public float AngilarAbsoluteImpulseDeltaLimit;
        public float AbsoluteImpulseDeltaLimit;
        private global::UnityEngine.Vector3 _oldVelocity;
        private global::UnityEngine.Vector3 _oldAngularVelocity;

        // PORTED_RVA: 0x4a5c5a4
        private void FixedUpdate()
        {
            global::UnityEngine.Vector3 velocityDelta = _oldVelocity - Rigidbody.linearVelocity;
            if (velocityDelta.sqrMagnitude > ImpulseDeltaTrigger * ImpulseDeltaTrigger && _oldVelocity.sqrMagnitude < Rigidbody.linearVelocity.sqrMagnitude)
            {
                Rigidbody.linearVelocity = _oldVelocity + velocityDelta.normalized * AbsoluteImpulseDeltaLimit;
            }

            global::UnityEngine.Vector3 angularDelta = _oldAngularVelocity - Rigidbody.angularVelocity;
            if (velocityDelta.sqrMagnitude > AngularDeltaTrigger * AngularDeltaTrigger && _oldAngularVelocity.sqrMagnitude < Rigidbody.angularVelocity.sqrMagnitude)
            {
                Rigidbody.angularVelocity = _oldAngularVelocity + angularDelta.normalized * AngilarAbsoluteImpulseDeltaLimit;
            }

            _oldAngularVelocity = Rigidbody.angularVelocity;
            _oldVelocity = Rigidbody.linearVelocity;
        }

        // PORTED_RVA: 0x4a5c8d4
        public HighDeltaImpulseCutter()
        {
            AngularDeltaTrigger = 20f;
        }
    }
}
