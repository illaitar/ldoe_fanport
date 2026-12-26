// PORTED_CLASS: Assets.Core.Any.Tween.TweenAnimation
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public abstract class TweenAnimation : MonoBehaviour
    {
        [Space]
        public AnimationCurve Curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

        [Space]
        public bool AutoPlay;

        [Space]
        public float Delay;
        public float EndDelay;
        public float Duration;

        [Space]
        public bool Loop;
        public bool PinPong;

        [Space]
        public bool InLocal;

        protected bool _pinPong;
        protected bool _loop;
        private bool _animate;
        private bool _attached;
        protected float _counter;
        protected List<Action<TweenAnimation>> _finishCallbacks = new List<Action<TweenAnimation>>();
        protected List<Action> _onProcessActions = new List<Action>();
        protected List<Action<TweenAnimation>> _removeList = new List<Action<TweenAnimation>>();

        // PORTED_RVA: 0x5337c9c
        public bool IsPlaying { get; private set; }

        // PORTED_RVA: 0x5337cac
        public bool IsFirstPinPongPhase => _pinPong;

        // PORTED_RVA: 0x5337cb4
        public float Progress => _counter / Duration;

        // PORTED_RVA: 0x5334ae4
        [ContextMenu("Play")]
        public virtual void Play(bool immediately = false, MonoBehaviour hostGameObject = null)
        {
            MonoBehaviour host = hostGameObject == null ? this : hostGameObject;
            if (Duration > 0f && !immediately)
            {
                IsPlaying = true;
                _loop = Loop;
                _pinPong = PinPong;
                _counter = 0f;
                if (Delay <= 0f)
                {
                    _animate = true;
                    Attach();
                }
                else
                {
                    host.StartCoroutine(Animation());
                }
                OnStartAnimation();
            }
            else
            {
                OnProcessImmediately();
                CallFinish();
            }
        }

        // PORTED_RVA: 0x53352f0
        public float EvaluateCurrentProgress()
        {
            return Curve.Evaluate(_counter / Duration);
        }

        // PORTED_RVA: 0x5337fb8
        public void Awake()
        {
            if (AutoPlay)
            {
                Play();
            }
        }

        // PORTED_RVA: 0x5337fd8
        public void Stop()
        {
            Detach();
            _animate = false;
            IsPlaying = false;
            StopAllCoroutines();
            _finishCallbacks.Clear();
            _onProcessActions.Clear();
        }

        // PORTED_RVA: 0x5338120
        public void StopAndReset()
        {
            Detach();
            _animate = false;
            IsPlaying = false;
            StopAllCoroutines();
            _finishCallbacks.Clear();
            _onProcessActions.Clear();
            Reset();
        }

        // PORTED_RVA: 0x5337ec4
        private IEnumerator Animation()
        {
            yield return new WaitForSeconds(Delay);
            _animate = true;
            Attach();
        }

        // PORTED_RVA: 0x5338210
        public void AddOnFinish(Action<TweenAnimation> act)
        {
            _finishCallbacks.Add(act);
        }

        // PORTED_RVA: 0x53382bc
        public void AddOnProcess(Action act)
        {
            _onProcessActions.Add(act);
        }

        // PORTED_RVA: 0x5338368
        public void ChangeLoopState(bool isLoop)
        {
            _loop = isLoop;
        }

        // PORTED_RVA: 0x5338370
        private void OnLateUpdate()
        {
            if (!_animate)
            {
                return;
            }
            if (_counter < Duration)
            {
                _counter += Time.deltaTime;
                ProcessUpdate();
                return;
            }
            if (_pinPong)
            {
                _pinPong = false;
                PinPongReset();
                _counter = 0f;
                return;
            }
            if (_loop)
            {
                _pinPong = PinPong;
                Reset();
                _counter = 0f;
                return;
            }
            _animate = false;
            Detach();
            if (EndDelay > 0f)
            {
                StartCoroutine(DelayEndAnimation());
            }
            else
            {
                EndPlay();
            }
        }

        // PORTED_RVA: 0x533844c
        private void ProcessUpdate()
        {
            OnProcessUpdate();
            foreach (Action action in _onProcessActions)
            {
                action();
            }
        }

        // PORTED_RVA: 0x5338600
        public void SetCurrentAnimationTimeStamp(float animationTimeStamp)
        {
            _counter = animationTimeStamp;
        }

        // PORTED_RVA: 0x533858c
        private IEnumerator DelayEndAnimation()
        {
            yield return new WaitForSeconds(EndDelay);
            EndPlay();
        }

        // PORTED_RVA: 0x53385f8
        private void EndPlay()
        {
            IsPlaying = false;
            CallFinish();
        }

        // PORTED_RVA: 0x5338630
        public void ClearCallbacks()
        {
            _finishCallbacks.Clear();
        }

        // PORTED_RVA: 0x5337cc4
        private void CallFinish()
        {
            if (_finishCallbacks.Count < 1)
            {
                return;
            }
            _removeList.AddRange(_finishCallbacks);
            ClearCallbacks();
            foreach (Action<TweenAnimation> callback in _removeList)
            {
                callback(this);
            }
            _removeList.Clear();
            _onProcessActions.Clear();
        }

        protected abstract void OnProcessImmediately();
        protected abstract void OnProcessUpdate();
        protected abstract void PinPongReset();
        protected abstract void Reset();

        // PORTED_RVA: 0x53369fc
        protected virtual void OnStartAnimation()
        {
        }

        // PORTED_RVA: 0x5337f30
        private void Attach()
        {
            if (!_attached)
            {
                TweeAnimationManager.OnLateUpdate += OnLateUpdate;
                _attached = true;
            }
        }

        // PORTED_RVA: 0x533809c
        private void Detach()
        {
            if (_attached)
            {
                TweeAnimationManager.OnLateUpdate -= OnLateUpdate;
                _attached = false;
            }
        }

        // PORTED_RVA: 0x53386a0
        private void OnDestroy()
        {
            Detach();
            StopAndReset();
            _onProcessActions.Clear();
            _removeList.Clear();
            _finishCallbacks.Clear();
        }

        // PORTED_RVA: 0x5334e0c
        protected TweenAnimation()
        {
        }
    }
}
