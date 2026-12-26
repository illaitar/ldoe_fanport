// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.ChainsawEquipmentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class ChainsawEquipmentController : global::Assets.Core.Game.Battle.Equipment.EquipmentController
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.ParticleSystem _idleSmokeSfx;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.ParticleSystem _attackSfx;

        // PORTED_RVA: 0x4aa60f4
        private void OnEnable()
        {
            if (_idleSmokeSfx != null)
            {
                _idleSmokeSfx.Play();
            }
            if (_attackSfx != null)
            {
                _attackSfx.Stop();
            }
        }

        // PORTED_RVA: 0x4aa61b0
        private void OnDisable()
        {
            if (_idleSmokeSfx != null)
            {
                _idleSmokeSfx.Stop();
            }
            if (_attackSfx != null)
            {
                _attackSfx.Stop();
            }
        }

        // PORTED_RVA: 0x4aa626c
        public void Attack()
        {
            if (_attackSfx != null)
            {
                _attackSfx.Play();
            }
        }

        // PORTED_RVA: 0x4aa62f0
        public void Done()
        {
            if (_attackSfx != null)
            {
                _attackSfx.Stop();
            }
        }

        // PORTED_RVA: 0x4aa6374
        public ChainsawEquipmentController()
        {
        }
    }
}
