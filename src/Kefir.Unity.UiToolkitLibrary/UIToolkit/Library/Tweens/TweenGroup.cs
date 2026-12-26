// PORTED_CLASS: UIToolkit.Library.Tweens.TweenGroup
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace UIToolkit.Library.Tweens
{
    [UxmlObject]
    public sealed class TweenGroup
    {
        [Serializable]
        public sealed class UxmlSerializedData : UnityEngine.UIElements.UxmlSerializedData
        {
            [SerializeReference]
            [UxmlObjectReference("tweens")]
            private List<VisualElementTween.UxmlSerializedData> Tweens;

            [SerializeField]
            private TweenTiming Timing;

            [SerializeField]
            [TweenGroupHeader]
            private string Id;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags Tweens_UxmlAttributeFlags;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags Timing_UxmlAttributeFlags;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags Id_UxmlAttributeFlags;

            // PORTED_RVA: 0x8c66b54
            public UxmlSerializedData()
            {
            }

            // PORTED_RVA: 0x8c6673c
            public override object CreateInstance()
            {
                return new TweenGroup();
            }

            // PORTED_RVA: 0x8c6678c
            public override void Deserialize(object obj)
            {
                TweenGroup e = (TweenGroup)obj;
                if (ShouldWriteAttributeValue(Id_UxmlAttributeFlags))
                {
                    e.Id = Id;
                }
                if (ShouldWriteAttributeValue(Timing_UxmlAttributeFlags))
                {
                    e.Timing = Timing;
                }
                if (ShouldWriteAttributeValue(Tweens_UxmlAttributeFlags))
                {
                    List<VisualElementTween> list = new List<VisualElementTween>();
                    if (Tweens != null)
                    {
                        for (int i = 0; i < Tweens.Count; i++)
                        {
                            if (Tweens[i] == null)
                            {
                                list.Add(null);
                            }
                            else
                            {
                                VisualElementTween item = (VisualElementTween)Tweens[i].CreateInstance();
                                Tweens[i].Deserialize(item);
                                list.Add(item);
                            }
                        }
                    }
                    e.Tweens = list;
                }
            }
        }

        private TweenAnimationElement _owner;
        private bool _isCompleteTracked;
        private bool _isStarting;

        // PORTED_RVA: 0x8c65a18
        // PORTED_RVA: 0x8c65ab4
        public event Action Complete;

        // PORTED_RVA: 0x8c65b50
        // PORTED_RVA: 0x8c65b58
        [TweenGroupHeader]
        [UxmlAttribute]
        public string Id { get; set; }

        // PORTED_RVA: 0x8c65b60
        // PORTED_RVA: 0x8c65b68
        [UxmlAttribute]
        public TweenTiming Timing { get; set; }

        // PORTED_RVA: 0x8c65b70
        // PORTED_RVA: 0x8c65b78
        [UxmlObjectReference("tweens")]
        public List<VisualElementTween> Tweens { get; set; } = new List<VisualElementTween>();

        // PORTED_RVA: 0x8c64054
        public bool IsPlaying => HasPlayingTween();

        // PORTED_RVA: 0x8c65cb0
        public float Duration => GetMaxDuration();

        // PORTED_RVA: 0x8c666b4
        public TweenGroup()
        {
        }

        // PORTED_RVA: 0x8c65df4
        public void Play(bool immediately = false)
        {
            BindTweens();
            _isStarting = true;
            foreach (VisualElementTween tween in Tweens)
            {
                tween.Play(immediately);
            }
            FinishStarting();
        }

        // PORTED_RVA: 0x8c660c0
        public void PlayInvert(bool immediately = false)
        {
            BindTweens();
            _isStarting = true;
            foreach (VisualElementTween tween in Tweens)
            {
                tween.PlayInvert(immediately);
            }
            FinishStarting();
        }

        // PORTED_RVA: 0x8c636a8
        public void Stop()
        {
            foreach (VisualElementTween tween in Tweens)
            {
                tween.Stop();
            }
        }

        // PORTED_RVA: 0x8c6625c
        public void StopAndReset()
        {
            BindTweens();
            foreach (VisualElementTween tween in Tweens)
            {
                tween.StopAndReset();
            }
        }

        // PORTED_RVA: 0x8c663bc
        public void SetCurrentTime(float time)
        {
            BindTweens();
            foreach (VisualElementTween tween in Tweens)
            {
                tween.SetCurrentTime(time);
            }
        }

        // PORTED_RVA: 0x6881f50
        public T GetTween<T>(string id) where T : VisualElementTween
        {
            if (TryGetTween<T>(id, out T tween))
            {
                return tween;
            }
            throw new KeyNotFoundException($"Tween with id '{id}' and type {typeof(T).Name} not found in group '{Id}'");
        }

        // PORTED_RVA: 0x6882040
        public bool TryGetTween<T>(string id, out T tween) where T : VisualElementTween
        {
            foreach (VisualElementTween item in Tweens)
            {
                if (item.Id == id && item is T typed)
                {
                    BindTween(typed);
                    tween = typed;
                    return true;
                }
            }
            tween = null;
            return false;
        }

        // PORTED_RVA: 0x8c633c4
        internal void Bind(TweenAnimationElement owner)
        {
            _owner = owner;
            if (!_isCompleteTracked)
            {
                foreach (VisualElementTween tween in Tweens)
                {
                    tween.Complete += OnTweenComplete;
                }
                _isCompleteTracked = true;
            }
        }

        // PORTED_RVA: 0x8c63fec
        internal void BindTween(VisualElementTween tween)
        {
            VisualElement target = _owner.ResolveTarget(tween);
            tween.Bind(_owner, target, Timing);
        }

        // PORTED_RVA: 0x8c643b8
        internal void FrameTick(int frame, float deltaTime)
        {
            foreach (VisualElementTween tween in Tweens)
            {
                tween.FrameTick(frame, deltaTime);
            }
        }

        // PORTED_RVA: 0x8c65360
        internal void PreviewTick(float deltaTime)
        {
            foreach (VisualElementTween tween in Tweens)
            {
                if (tween.IsBound)
                {
                    tween.Tick(deltaTime);
                }
            }
        }

        // PORTED_RVA: 0x8c65f5c
        private void BindTweens()
        {
            foreach (VisualElementTween tween in Tweens)
            {
                BindTween(tween);
            }
        }

        // PORTED_RVA: 0x8c65b80
        private bool HasPlayingTween()
        {
            foreach (VisualElementTween tween in Tweens)
            {
                if (tween.IsPlaying)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8c65cb4
        private float GetMaxDuration()
        {
            float max = 0f;
            foreach (VisualElementTween tween in Tweens)
            {
                if (tween.Duration >= max)
                {
                    max = tween.Duration;
                }
            }
            return max;
        }

        // PORTED_RVA: 0x8c66088
        private void FinishStarting()
        {
            _isStarting = false;
            if (!HasPlayingTween())
            {
                Complete?.Invoke();
            }
        }

        // PORTED_RVA: 0x8c66678
        private void OnTweenComplete()
        {
            if (!_isStarting && !HasPlayingTween())
            {
                Complete?.Invoke();
            }
        }
    }
}
