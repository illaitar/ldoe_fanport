// PORTED_CLASS: Assets.AutoDestruct
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets
{
    public class AutoDestruct : MonoBehaviour
    {
        public bool PlayAuto = true;
        public bool DestroyAuto = true;
        public float StopTime = -1f;
        public float DeadTime;
        public GameObject DestroyOnStop;
        public string SortingLayer = "Default";
        public float SpeedControl = 1f;
        private bool _stopped;
        private float _stopTime;
        private float _deadTime;
        private readonly List<GameObject> _children = new List<GameObject>();
        private List<ParticleSystem> _particleSystems;

        // PORTED_RVA: 0x53c61fc
        public float CurrentDeadTime => _deadTime;

        // PORTED_RVA: 0x53c6204
        public void Awake()
        {
            foreach (Transform child in transform)
            {
                _children.Add(child.gameObject);
            }

            _particleSystems = transform.GetComponentsInChildren<ParticleSystem>().ToList();
            if (PlayAuto)
            {
                Play();
            }
        }

        // PORTED_RVA: 0x53c682c
        public void SetStopTime(float stopTime)
        {
            StopTime = stopTime;
            _stopTime = stopTime;
        }

        // PORTED_RVA: 0x53c6838
        public void Stop()
        {
            _stopTime = 0f;
        }

        // PORTED_RVA: 0x53c6840
        public void StopInstant()
        {
            if (DestroyAuto)
            {
                Destroy(gameObject);
                return;
            }

            foreach (GameObject child in _children)
            {
                child.SetActive(false);
            }
        }

        // PORTED_RVA: 0x53c6590
        public void Play()
        {
            _stopTime = StopTime;
            _deadTime = DeadTime;
            foreach (GameObject child in _children)
            {
                child.SetActive(true);
            }

            foreach (ParticleSystem ps in _particleSystems)
            {
                ps.enableEmission = true;
            }

            if (DestroyOnStop != null)
            {
                DestroyOnStop.SetActive(true);
            }
        }

        // PORTED_RVA: 0x53c69d4
        public void Update()
        {
            if (_stopTime > -1f)
            {
                _stopTime = Mathf.MoveTowards(_stopTime, 0f, Time.deltaTime * SpeedControl);
                if (Mathf.Approximately(_stopTime, 0f))
                {
                    foreach (ParticleSystem ps in _particleSystems)
                    {
                        ps.enableEmission = false;
                    }

                    if (DestroyOnStop != null)
                    {
                        DestroyOnStop.SetActive(false);
                    }

                    _stopped = true;
                }
            }

            if (_stopped)
            {
                _deadTime = Mathf.MoveTowards(_deadTime, 0f, Time.deltaTime * SpeedControl);
                if (Mathf.Approximately(_deadTime, 0f))
                {
                    StopInstant();
                }
            }
        }

        // PORTED_RVA: 0x53c6ccc
        public AutoDestruct()
        {
        }
    }
}
