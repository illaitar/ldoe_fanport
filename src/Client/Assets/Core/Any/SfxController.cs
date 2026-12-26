// PORTED_CLASS: Assets.Core.Any.SfxController
#pragma warning disable 0169, 0414
using System;
using System.Collections;
using UnityEngine;

namespace Assets.Core.Any
{
    public class SfxController : MonoBehaviour
    {
        public GameObject GameObject;
        public Transform Transform;
        public ParticleSystem Particles;
        [Space]
        public float DestructDelayTime;
        private Vector3 _defaultPosition;
        private Quaternion _defaultRotation;
        private float _destructDelayTimer;
        private bool _destruct;

        // PORTED_RVA: 0x5324a2c
        public void Awake()
        {
            _defaultPosition = Transform.localPosition;
            _defaultRotation = Transform.localRotation;
            OnAwake();
            StopParticles();
        }

        // PORTED_RVA: 0x5324a8c
        protected virtual void OnAwake()
        {
        }

        // PORTED_RVA: 0x5324a90
        public virtual void StopParticles()
        {
            Particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        // PORTED_RVA: 0x5324aac
        protected virtual void StartParticles()
        {
            Particles.Play(true);
        }

        // PORTED_RVA: 0x5324ac8
        public void OnEnable()
        {
            StopParticles();
        }

        // PORTED_RVA: 0x5324ad4
        public void Activate(bool setTarget, Vector3 targetPosition, Vector3 sourcePosition, bool longWait = false)
        {
            if (GameObject.activeSelf && GameObject.activeInHierarchy)
            {
                StartCoroutine(ActivateDelay(setTarget, targetPosition, sourcePosition, longWait));
            }
        }

        // PORTED_RVA: 0x5324b9c
        private IEnumerator ActivateDelay(bool setTarget, Vector3 targetPosition, Vector3 sourcePosition, bool longWait)
        {
            yield return new WaitForEndOfFrame();
            if (longWait)
            {
                yield return new WaitForEndOfFrame();
            }

            if (setTarget)
            {
                Transform.position = targetPosition;
                Transform.rotation = Quaternion.LookRotation(targetPosition - sourcePosition);
                Transform.rotation = Quaternion.Euler(0f, Transform.rotation.eulerAngles.y, 0f);
            }
            else
            {
                Transform.localPosition = _defaultPosition;
                Transform.localRotation = _defaultRotation;
            }

            StartParticles();
        }

        // PORTED_RVA: 0x5324c8c
        public void Activate(Vector3 position, Quaternion rotation)
        {
            if (GameObject.activeSelf && GameObject.activeInHierarchy)
            {
                StartCoroutine(ActivateDelay(position, rotation));
            }
        }

        // PORTED_RVA: 0x5324d4c
        private IEnumerator ActivateDelay(Vector3 position, Quaternion rotation)
        {
            yield return new WaitForEndOfFrame();
            Transform.position = position;
            Transform.rotation = rotation;
            StartParticles();
        }

        // PORTED_RVA: 0x5324e2c
        public void Destruct(Action onComplete = null)
        {
            if (GameObject.activeSelf && GameObject.activeInHierarchy)
            {
                StartCoroutine(DestructDelay(onComplete));
            }
            else
            {
                onComplete?.Invoke();
            }
        }

        // PORTED_RVA: 0x5324eb4
        private IEnumerator DestructDelay(Action onComplete)
        {
            StopParticles();
            yield return new WaitForSeconds(DestructDelayTime);
            if (onComplete == null)
            {
                Destroy(GameObject);
            }
            else
            {
                onComplete();
            }
        }

        // PORTED_RVA: 0x5324114
        public SfxController()
        {
        }
    }
}
