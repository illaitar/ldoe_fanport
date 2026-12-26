// PORTED_CLASS: Assets.Core.Any.SfxSpeedController
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Core.Any
{
    public class SfxSpeedController : MonoBehaviour
    {
        public float Speed = 1f;
        private List<ParticleSystem> _particleSystems = new List<ParticleSystem>();
        private List<Animator> _animators = new List<Animator>();
        private List<AutoDestruct> _autoDestructs = new List<AutoDestruct>();
        private float _speedOld;

        // PORTED_RVA: 0x532a384
        public void Start()
        {
            _particleSystems = transform.GetComponentsInChildren<ParticleSystem>().ToList();
            ParticleSystem ps = transform.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                _particleSystems.Add(ps);
            }

            _animators = transform.GetComponentsInChildren<Animator>().ToList();
            Animator anim = transform.GetComponent<Animator>();
            if (anim != null)
            {
                _animators.Add(anim);
            }

            _autoDestructs = transform.GetComponentsInChildren<AutoDestruct>().ToList();
            AutoDestruct ad = transform.GetComponent<AutoDestruct>();
            if (ad != null)
            {
                _autoDestructs.Add(ad);
            }
        }

        // PORTED_RVA: 0x532a768
        public void Update()
        {
            if (Mathf.Approximately(Speed, _speedOld))
            {
                return;
            }

            foreach (ParticleSystem ps in _particleSystems)
            {
                ParticleSystem.MainModule main = ps.main;
                main.simulationSpeed = Speed;
            }

            foreach (Animator anim in _animators)
            {
                anim.speed = Speed;
            }

            foreach (AutoDestruct ad in _autoDestructs)
            {
                ad.SpeedControl = Speed;
            }

            _speedOld = Speed;
        }

        // PORTED_RVA: 0x532ab44
        public void ChangeSpeed(float speed)
        {
            Speed = speed;
        }

        // PORTED_RVA: 0x532ab4c
        public SfxSpeedController()
        {
        }
    }
}
