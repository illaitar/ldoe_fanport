// PORTED_CLASS: Assets.Core.Game.Field.AnimationViews.AnimationView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Field.AnimationViews
{
    public class AnimationView : MonoBehaviour
    {
        public delegate void AnimationEnd(AnimationView sender);

        public bool IsPlaySound = true;
        protected Animator _animator;
        protected Animation _animation;
        protected IDictionary<string, object> Parameters = new Dictionary<string, object>();
        private bool _destroyed;
        private bool _OnFinishSented;

        public event AnimationEnd OnFinished;
        public event AnimationEnd OnCallDestroy;

        // PORTED_RVA: 0x5315f94
        // PORTED_RVA: 0x5315f9c
        public bool IsPlaying { get; protected set; }

        // PORTED_RVA: 0x5315fa4
        // PORTED_RVA: 0x5315fac
        protected GameManager _gameManager { get; private set; }

        // PORTED_RVA: 0x5315fb4
        public virtual void Init(GameManager gameManager, IDictionary<string, object> parameters)
        {
            _gameManager = gameManager;
            _destroyed = false;
            if (parameters != null)
            {
                Parameters = parameters;
            }

            _animator = GetComponent<Animator>();
            _animation = GetComponent<Animation>();
            IsPlaying = false;
        }

        // PORTED_RVA: 0x67e1d78
        protected T GetParam<T>(string key)
        {
            return Parameters.ContainsKey(key) ? (T)Parameters[key] : default;
        }

        // PORTED_RVA: 0x531607c
        public void PlayAnyState(string effectActivate)
        {
            if (_animator != null)
            {
                _animator.Play(effectActivate);
            }
        }

        // PORTED_RVA: 0x5316114
        public void Play()
        {
            if (_destroyed || !gameObject.activeInHierarchy)
            {
                return;
            }

            IsPlaying = true;
            _OnFinishSented = false;
            StartCoroutine(Animate());
        }

        // PORTED_RVA: 0x5316178
        public void Stop()
        {
            IsPlaying = false;
            StopAllCoroutines();
            if (!_OnFinishSented)
            {
                _OnFinishSented = true;
                OnFinished?.Invoke(this);
            }

            OnStopped();
        }

        // PORTED_RVA: 0x53161fc
        protected virtual void OnStopped()
        {
        }

        // PORTED_RVA: 0x5316200
        protected virtual IEnumerator Animate()
        {
            yield break;
        }

        // PORTED_RVA: 0x5316280
        public virtual void Active()
        {
        }

        // PORTED_RVA: 0x5316284
        public void DoDestroy()
        {
            if (_destroyed)
            {
                return;
            }

            _destroyed = true;
            if (IsPlaying)
            {
                Stop();
            }

            StopAllCoroutines();
            if (OnCallDestroy != null)
            {
                OnCallDestroy.Invoke(this);
                return;
            }

            Destroy(gameObject);
        }

        // PORTED_RVA: 0x531634c
        public virtual void OnDestroyed()
        {
        }

        // PORTED_RVA: 0x53161cc
        public void OnFinishing()
        {
            if (!_OnFinishSented)
            {
                _OnFinishSented = true;
                OnFinished?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x5316350
        private void OnDestroy()
        {
            OnDestroyed();
        }

        // PORTED_RVA: 0x531635c
        public AnimationView()
        {
        }
    }
}
