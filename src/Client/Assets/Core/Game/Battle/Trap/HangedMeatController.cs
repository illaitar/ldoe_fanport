// PORTED_CLASS: Assets.Core.Game.Battle.Trap.HangedMeatController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Battle.Target;
using UnityEngine;

namespace Assets.Core.Game.Battle.Trap
{
    public class HangedMeatController : MonoBehaviour
    {
        public Animator Animator;
        private int _parameterActivate;
        private int _parameterDeactivate;
        private int _parameterSpeed;
        private float _speed;
        private float _speedNext;

        // PORTED_RVA: 0x4a4ecf0
        public event Action<Collider> OnEnter;

        // PORTED_RVA: 0x4a4ee50
        public event Action<Collider> OnExit;

        // PORTED_RVA: 0x4a4efb0
        public void Start()
        {
            _parameterActivate = Animator.StringToHash("Activate");
            _parameterDeactivate = Animator.StringToHash("Deactivate");
            _parameterSpeed = Animator.StringToHash("Speed");
            _speed = 1f;
            _speedNext = 1f;
        }

        // PORTED_RVA: 0x4a4f060
        public void Update()
        {
            _speed = Mathf.MoveTowards(_speed, _speedNext, Time.deltaTime);
            if (Mathf.Approximately(_speed, _speedNext))
            {
                _speedNext = UnityEngine.Random.Range(0.25f, 1.5f);
            }
            Animator.SetFloat(_parameterSpeed, _speed);
        }

        // PORTED_RVA: 0x4a4f14c
        public void OnTriggerEnter(Collider other)
        {
            if (!IsCompanionTrigger(other))
            {
                Animator.SetTrigger(_parameterActivate);
                OnEnter?.Invoke(other);
            }
        }

        // PORTED_RVA: 0x4a4f234
        public void OnTriggerExit(Collider other)
        {
            if (!IsCompanionTrigger(other))
            {
                Animator.SetTrigger(_parameterDeactivate);
                OnExit?.Invoke(other);
            }
        }

        // PORTED_RVA: 0x4a4f1b0
        private static bool IsCompanionTrigger(Collider other)
        {
            if (!other.TryGetComponent<DoorTriggerController>(out var trigger))
            {
                return false;
            }
            return trigger.CharacterModel != null && trigger.CharacterModel.IsCompanion;
        }

        // PORTED_RVA: 0x4a4f298
        public HangedMeatController()
        {
        }
    }
}
