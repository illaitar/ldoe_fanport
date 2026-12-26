// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.MinigunFxController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class MinigunFxController : global::Assets.Core.Game.Battle.Equipment.WeaponFxController
    {
        public global::UnityEngine.Transform Transform;
        public global::UnityEngine.Renderer Renderer;
        [global::UnityEngine.SpaceAttribute]
        public float SpinAcceleration = 15f;
        public float SpinSpeedMax = 30f;
        public float SpinDeceleration = 3f;
        private float _speed;
        private float _emitSpeed;
        private bool _played;
        private int _shaderEmissionID;
        private bool _inited;

        // PORTED_RVA: 0x4aac29c
        public void Init()
        {
            _shaderEmissionID = global::UnityEngine.Shader.PropertyToID("_EmitValue");
            _inited = true;
        }

        // PORTED_RVA: 0x4aac2f4
        public override void Play()
        {
            if (!_inited)
            {
                Init();
            }
            _played = true;
            _speed = global::UnityEngine.Mathf.Clamp(_speed + SpinAcceleration, -SpinSpeedMax, SpinSpeedMax);
            _emitSpeed = global::UnityEngine.Mathf.Clamp(_emitSpeed + SpinAcceleration * 0.25f, -SpinSpeedMax, SpinSpeedMax);
        }

        // PORTED_RVA: 0x4aac354
        public override void Stop()
        {
            Renderer.sharedMaterial.SetFloat(_shaderEmissionID, 0f);
            _played = false;
        }

        // PORTED_RVA: 0x4aac390
        public void Update()
        {
            if (!_played)
            {
                return;
            }

            Transform.Rotate(0f, 0f, _speed);
            float t = _emitSpeed / SpinSpeedMax;
            Renderer.sharedMaterial.SetFloat(_shaderEmissionID, t > 0.5f ? t * 2f - 1f : 0f);
            _speed = global::UnityEngine.Mathf.MoveTowards(_speed, 0f, SpinDeceleration);
            _emitSpeed = global::UnityEngine.Mathf.MoveTowards(_emitSpeed, 0f, SpinDeceleration * 0.5f);
        }

        // PORTED_RVA: 0x4aac458
        public MinigunFxController()
        {
        }
    }
}
