// PORTED_CLASS: UIToolkit.Library.Tweens.VisualElementTween
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace UIToolkit.Library.Tweens
{
    [UxmlObject]
    public abstract class VisualElementTween
    {
        [Serializable]
        public abstract class UxmlSerializedData : UnityEngine.UIElements.UxmlSerializedData
        {
            [SerializeField]
            [UxmlAttribute("curve")]
            private TweenCurve CurveData;

            [SerializeField]
            private string Id;

            [ElementName]
            [SerializeField]
            private string Target;

            [SerializeField]
            private bool AutoPlay;

            [SerializeField]
            private float Delay;

            [SerializeField]
            private float EndDelay;

            [SerializeField]
            private float Duration;

            [SerializeField]
            private bool Loop;

            [SerializeField]
            private bool PinPong;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags CurveData_UxmlAttributeFlags;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags Id_UxmlAttributeFlags;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags Target_UxmlAttributeFlags;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags AutoPlay_UxmlAttributeFlags;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags Delay_UxmlAttributeFlags;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags EndDelay_UxmlAttributeFlags;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags Duration_UxmlAttributeFlags;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags Loop_UxmlAttributeFlags;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags PinPong_UxmlAttributeFlags;

            // PORTED_RVA: 0x8c627f0
            protected UxmlSerializedData()
            {
            }

            // PORTED_RVA: 0x8c6239c
            public override void Deserialize(object obj)
            {
                VisualElementTween e = (VisualElementTween)obj;
                if (ShouldWriteAttributeValue(Id_UxmlAttributeFlags))
                {
                    e.Id = Id;
                }
                if (ShouldWriteAttributeValue(Target_UxmlAttributeFlags))
                {
                    e.Target = Target;
                }
                if (ShouldWriteAttributeValue(CurveData_UxmlAttributeFlags) && CurveData != null)
                {
                    e.CurveData = UxmlSerializedDataUtility.CopySerialized<TweenCurve>(CurveData);
                }
                if (ShouldWriteAttributeValue(AutoPlay_UxmlAttributeFlags))
                {
                    e.AutoPlay = AutoPlay;
                }
                if (ShouldWriteAttributeValue(Delay_UxmlAttributeFlags))
                {
                    e.Delay = Delay;
                }
                if (ShouldWriteAttributeValue(EndDelay_UxmlAttributeFlags))
                {
                    e.EndDelay = EndDelay;
                }
                if (ShouldWriteAttributeValue(Duration_UxmlAttributeFlags))
                {
                    e.Duration = Duration;
                }
                if (ShouldWriteAttributeValue(Loop_UxmlAttributeFlags))
                {
                    e.Loop = Loop;
                }
                if (ShouldWriteAttributeValue(PinPong_UxmlAttributeFlags))
                {
                    e.PinPong = PinPong;
                }
            }
        }

        private readonly List<Action<VisualElementTween>> _finishCallbacks = new List<Action<VisualElementTween>>();
        private readonly List<Action<VisualElementTween>> _removeList = new List<Action<VisualElementTween>>();
        private TweenAnimationElement _owner;
        private VisualElement _target;
        private TweenTiming _timing;
        protected float _counter;
        private float _delayCounter;
        private int _playFrame = -1;
        private int _lastTickFrame = -1;
        private bool _pinPong;
        private bool _isAnimate;
        private bool _isStartDelay;
        private bool _isEndDelay;

        // PORTED_RVA: 0x8c66554
        // PORTED_RVA: 0x8c66e5c
        public event Action Complete;

        // PORTED_RVA: 0x8c66ef8
        // PORTED_RVA: 0x8c66f00
        [UxmlAttribute]
        public string Id { get; set; }

        // PORTED_RVA: 0x8c66f08
        // PORTED_RVA: 0x8c66f10
        [ElementName]
        [UxmlAttribute]
        public string Target { get; set; }

        // PORTED_RVA: 0x8c66f18
        // PORTED_RVA: 0x8c66f20
        [UxmlAttribute("curve")]
        public TweenCurve CurveData { get; set; } = new TweenCurve(AnimationCurve.EaseInOut(0f, 0f, 1f, 1f));

        // PORTED_RVA: 0x8c66f28
        public AnimationCurve Curve => CurveData.Value;

        // PORTED_RVA: 0x8c66f40
        // PORTED_RVA: 0x8c66f48
        [UxmlAttribute]
        public bool AutoPlay { get; set; }

        // PORTED_RVA: 0x8c66f50
        // PORTED_RVA: 0x8c66f58
        [UxmlAttribute]
        public float Delay { get; set; }

        // PORTED_RVA: 0x8c66f60
        // PORTED_RVA: 0x8c66f68
        [UxmlAttribute]
        public float EndDelay { get; set; }

        // PORTED_RVA: 0x8c66f70
        // PORTED_RVA: 0x8c66f78
        [UxmlAttribute]
        public float Duration { get; set; } = 1f;

        // PORTED_RVA: 0x8c66f80
        // PORTED_RVA: 0x8c66f88
        [UxmlAttribute]
        public bool Loop { get; set; }

        // PORTED_RVA: 0x8c66f90
        // PORTED_RVA: 0x8c66f98
        [UxmlAttribute]
        public bool PinPong { get; set; }

        // PORTED_RVA: 0x8c66fa0
        // PORTED_RVA: 0x8c66fa8
        public bool IsPlaying { get; private set; }

        // PORTED_RVA: 0x8c66fb0
        public bool IsComplete { get; private set; }

        // PORTED_RVA: 0x8c66658
        public bool IsBound => _target != null;

        // PORTED_RVA: 0x8c62110
        protected VisualElementTween()
        {
        }

        // PORTED_RVA: 0x8c665f0
        public void Bind(TweenAnimationElement owner, VisualElement target, TweenTiming timing)
        {
            _owner = owner;
            _target = target;
            _timing = timing;
        }

        // PORTED_RVA: 0x8c65088
        public void Play(bool immediately = false)
        {
            OnPlay();
            PlayBase(immediately);
        }

        // PORTED_RVA: 0x8c66228
        public void PlayInvert(bool immediately = false)
        {
            OnPlayInvert();
            PlayBase(immediately);
        }

        // PORTED_RVA: 0x8c650bc
        public void Stop()
        {
            _finishCallbacks.Clear();
            _isAnimate = false;
            IsPlaying = false;
            ResetPinPong();
            _owner?.ReleaseTicking();
        }

        // PORTED_RVA: 0x8c66390
        public void StopAndReset()
        {
            Stop();
            OnPlay();
            ApplyAt(0f);
        }

        // PORTED_RVA: 0x8c66524
        public void SetCurrentTime(float time)
        {
            if (Duration <= 0f)
            {
                return;
            }
            _counter = Mathf.Clamp(time, 0f, Duration);
            ApplyAt(_counter / Duration);
        }

        // PORTED_RVA: 0x8c6480c
        public void AutoStart()
        {
            OnPlay();
            PlayBase(false);
            AutoStartSetup();
        }

        // PORTED_RVA: 0x8c6662c
        public void FrameTick(int frame, float deltaTime)
        {
            if (!IsPlaying || _playFrame == frame || _lastTickFrame == frame)
            {
                return;
            }
            _lastTickFrame = frame;
            ProcessUpdate(deltaTime);
        }

        // PORTED_RVA: 0x8c66668
        public void Tick(float deltaTime)
        {
            if (!IsPlaying)
            {
                return;
            }
            ProcessUpdate(deltaTime);
        }

        public abstract void ResetTarget(VisualElement target);

        // PORTED_RVA: 0x8c671b0
        public virtual bool IsTargetSupported(VisualElement target)
        {
            return true;
        }

        protected abstract void OnPlay();

        protected abstract void OnPlayInvert();

        protected abstract void OnPinPong();

        protected abstract void Apply(VisualElement target, float curveValue);

        // PORTED_RVA: 0x8c671b8
        protected virtual void AutoStartSetup()
        {
        }

        // PORTED_RVA: 0x8c671bc
        protected virtual void OnEndPlay()
        {
        }

        // PORTED_RVA: 0x8c66fb8
        private void PlayBase(bool immediately)
        {
            IsComplete = false;
            if (Duration <= 0f || immediately)
            {
                ApplyAt(1f);
                EndPlay(true);
                return;
            }
            IsPlaying = true;
            _pinPong = PinPong;
            _counter = 0f;
            _delayCounter = Delay;
            _isEndDelay = false;
            _isStartDelay = Delay > 0f;
            _isAnimate = Delay <= 0f;
            _playFrame = Time.frameCount;
            if (_timing == TweenTiming.Animation)
            {
                ApplyAt(0f);
            }
            else
            {
                ProcessUpdate(Time.deltaTime);
            }
            if (IsPlaying)
            {
                _owner.EnsureTicking();
            }
        }

        // PORTED_RVA: 0x8c67110
        private void ProcessUpdate(float deltaTime)
        {
            if (_isStartDelay)
            {
                ProcessStartDelay(deltaTime);
            }
            if (_isAnimate)
            {
                ProcessAnimation(deltaTime);
            }
            if (_isEndDelay)
            {
                ProcessEndDelay(deltaTime);
            }
        }

        // PORTED_RVA: 0x8c67294
        private void ProcessStartDelay(float deltaTime)
        {
            _delayCounter -= deltaTime;
            if (_delayCounter <= 0f)
            {
                _isStartDelay = false;
                _isAnimate = true;
                if (_timing == TweenTiming.Animation)
                {
                    _counter = -_delayCounter - deltaTime;
                }
            }
        }

        // PORTED_RVA: 0x8c672cc
        private void ProcessAnimation(float deltaTime)
        {
            if (_counter >= Duration)
            {
                if (!_pinPong)
                {
                    _isAnimate = false;
                    if (EndDelay > 0f)
                    {
                        _delayCounter = EndDelay;
                        _isEndDelay = true;
                        return;
                    }
                    EndPlay(false);
                    return;
                }
                _counter = 0f;
                OnPinPong();
                _pinPong = false;
            }
            Process(deltaTime);
        }

        // PORTED_RVA: 0x8c673a8
        private void Process(float deltaTime)
        {
            _counter += deltaTime;
            ApplyAt(_counter / Duration);
        }

        // PORTED_RVA: 0x8c67384
        private void ProcessEndDelay(float deltaTime)
        {
            _delayCounter -= deltaTime;
            if (_delayCounter <= 0f)
            {
                _isEndDelay = false;
                EndPlay(false);
            }
        }

        // PORTED_RVA: 0x8c671c0
        private void EndPlay(bool immediately)
        {
            ResetPinPong();
            if (!Loop || immediately)
            {
                OnEndPlay();
                IsPlaying = false;
                CallFinish();
                IsComplete = true;
                Complete?.Invoke();
            }
            else
            {
                _counter = 0f;
                ApplyAt(0f);
                _delayCounter = Delay;
                _isStartDelay = Delay > 0f;
                _isAnimate = Delay <= 0f;
            }
        }

        // PORTED_RVA: 0x8c673c0
        private void CallFinish()
        {
            if (_finishCallbacks.Count == 0)
            {
                return;
            }
            _removeList.AddRange(_finishCallbacks);
            _finishCallbacks.Clear();
            foreach (Action<VisualElementTween> callback in _removeList)
            {
                callback(this);
            }
            _removeList.Clear();
        }

        // PORTED_RVA: 0x8c67080
        private void ResetPinPong()
        {
            if (PinPong && !_pinPong)
            {
                OnPinPong();
            }
            _pinPong = PinPong;
        }

        // PORTED_RVA: 0x8c670c4
        private void ApplyAt(float normalizedTime)
        {
            Apply(_target, CurveData.Value.Evaluate(normalizedTime));
        }
    }
}
