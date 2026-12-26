// PORTED_CLASS: UIToolkit.Library.Tweens.TweenAnimationElement
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace UIToolkit.Library.Tweens
{
    [UxmlElement]
    public sealed class TweenAnimationElement : VisualElement
    {
        [Serializable]
        public new sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            [SerializeReference]
            [UxmlObjectReference("groups")]
            private List<TweenGroup.UxmlSerializedData> Groups;

            [SerializeField]
            [TweenGroupId]
            private string PreviewGroup;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags Groups_UxmlAttributeFlags;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags PreviewGroup_UxmlAttributeFlags;

            // PORTED_RVA: 0x8c6596c
            public UxmlSerializedData()
            {
            }

            // PORTED_RVA: 0x8c655a8
            public override object CreateInstance()
            {
                return new TweenAnimationElement();
            }

            // PORTED_RVA: 0x8c655f8
            public override void Deserialize(object obj)
            {
                base.Deserialize(obj);
                TweenAnimationElement e = (TweenAnimationElement)obj;
                if (ShouldWriteAttributeValue(Groups_UxmlAttributeFlags))
                {
                    List<TweenGroup> list = new List<TweenGroup>();
                    if (Groups != null)
                    {
                        for (int i = 0; i < Groups.Count; i++)
                        {
                            if (Groups[i] == null)
                            {
                                list.Add(null);
                            }
                            else
                            {
                                TweenGroup item = (TweenGroup)Groups[i].CreateInstance();
                                Groups[i].Deserialize(item);
                                list.Add(item);
                            }
                        }
                    }
                    e.Groups = list;
                }
                if (ShouldWriteAttributeValue(PreviewGroup_UxmlAttributeFlags))
                {
                    e.PreviewGroup = PreviewGroup;
                }
            }
        }

        private string _previewGroup;
        private IVisualElementScheduledItem _frameItem;
        private float _previewLastTime;
        private float _previewIdleTime;
        private IVisualElementScheduledItem _previewItem;

        // PORTED_RVA: 0x8c62f74
        // PORTED_RVA: 0x8c62f7c
        [UxmlObjectReference("groups")]
        public List<TweenGroup> Groups { get; set; } = new List<TweenGroup>();

        // PORTED_RVA: 0x8c62f8c
        [TweenGroupId]
        [UxmlAttribute]
        public string PreviewGroup
        {
            set
            {
                _previewGroup = value;
                RestartPreview();
            }
        }

        // PORTED_RVA: 0x8c62ff4
        public TweenAnimationElement()
        {
            RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
            RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
        }

        // PORTED_RVA: 0x8c63190
        public TweenGroup GetGroup(string id)
        {
            if (TryGetGroup(id, out TweenGroup group))
            {
                return group;
            }
            throw new KeyNotFoundException($"Tween group with id '{id}' not found in '{name}'");
        }

        // PORTED_RVA: 0x8c63228
        public bool TryGetGroup(string id, out TweenGroup group)
        {
            foreach (TweenGroup item in Groups)
            {
                if (item.Id == id)
                {
                    item.Bind(this);
                    group = item;
                    return true;
                }
            }
            group = null;
            return false;
        }

        // PORTED_RVA: 0x8c6357c
        public void Stop()
        {
            foreach (TweenGroup group in Groups)
            {
                group.Stop();
            }
        }

        // PORTED_RVA: 0x8c637d4
        internal VisualElement ResolveTarget(VisualElementTween tween)
        {
            if (string.IsNullOrEmpty(tween.Target))
            {
                return this;
            }
            return this.Q(tween.Target);
        }

        // PORTED_RVA: 0x8c63864
        internal void EnsureTicking()
        {
            if (_frameItem != null || !IsPlayerPanel() || !HasPlayingTween())
            {
                return;
            }
            _frameItem = schedule.Execute(OnFrame).Every(0L).Until(IsFrameTickingIdle);
        }

        // PORTED_RVA: 0x8c63cd8
        internal void ReleaseTicking()
        {
            if (!HasPlayingTween())
            {
                StopFrameTicking();
            }
        }

        // PORTED_RVA: 0x8c63dbc
        private bool BindForPreview(TweenGroup group, VisualElementTween tween, bool warnUnsupported)
        {
            VisualElement target = ResolveTarget(tween);
            if (target != null && tween.IsTargetSupported(target))
            {
                group.BindTween(tween);
                return true;
            }
            if (warnUnsupported)
            {
                Debug.LogWarning($"{tween.GetType().Name} in group '{group.Id}' of '{name}': target '{tween.Target}' is missing or has an unsupported type, preview skipped");
            }
            return false;
        }

        // PORTED_RVA: 0x8c63ba4
        private bool HasPlayingTween()
        {
            foreach (TweenGroup group in Groups)
            {
                if (group.IsPlaying)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8c64058
        private bool IsEditorPanel()
        {
            return panel != null && panel.contextType == ContextType.Editor;
        }

        // PORTED_RVA: 0x8c63ad8
        private bool IsPlayerPanel()
        {
            return panel != null && panel.contextType == ContextType.Player;
        }

        // PORTED_RVA: 0x8c64124
        private void BindGroups()
        {
            foreach (TweenGroup group in Groups)
            {
                group.Bind(this);
            }
        }

        // PORTED_RVA: 0x8c6425c
        private void OnFrame()
        {
            int frame = Time.frameCount;
            float deltaTime = Time.deltaTime;
            foreach (TweenGroup group in Groups)
            {
                group.FrameTick(frame, deltaTime);
            }
        }

        // PORTED_RVA: 0x8c64524
        private bool IsFrameTickingIdle()
        {
            if (!HasPlayingTween())
            {
                _frameItem = null;
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x8c63cfc
        private void StopFrameTicking()
        {
            if (_frameItem != null)
            {
                _frameItem.Pause();
                _frameItem = null;
            }
        }

        // PORTED_RVA: 0x8c64560
        private void AutoPlay()
        {
            foreach (TweenGroup group in Groups)
            {
                foreach (VisualElementTween tween in group.Tweens)
                {
                    if (tween.AutoPlay)
                    {
                        group.BindTween(tween);
                        tween.AutoStart();
                    }
                }
            }
        }

        // PORTED_RVA: 0x8c62fac
        private void RestartPreview()
        {
            if (!IsEditorPanel())
            {
                return;
            }
            StopPreview();
            if (!string.IsNullOrEmpty(_previewGroup))
            {
                PlayPreviewLoop(true);
                EnsurePreviewTicking();
            }
        }

        // PORTED_RVA: 0x8c64ef8
        private bool TryGetPreviewGroup(out TweenGroup group)
        {
            foreach (TweenGroup item in Groups)
            {
                if (item.Id == _previewGroup)
                {
                    item.Bind(this);
                    group = item;
                    return true;
                }
            }
            group = null;
            return false;
        }

        // PORTED_RVA: 0x8c64afc
        private void PlayPreviewLoop(bool warnUnsupported)
        {
            _previewIdleTime = 0f;
            if (!TryGetPreviewGroup(out TweenGroup group))
            {
                return;
            }
            foreach (VisualElementTween tween in group.Tweens)
            {
                if (BindForPreview(group, tween, warnUnsupported))
                {
                    tween.Play();
                }
            }
        }

        // PORTED_RVA: 0x8c64844
        private void StopPreview()
        {
            foreach (TweenGroup group in Groups)
            {
                foreach (VisualElementTween tween in group.Tweens)
                {
                    tween.Stop();
                    VisualElement target = ResolveTarget(tween);
                    if (target != null && tween.IsTargetSupported(target))
                    {
                        tween.ResetTarget(target);
                    }
                }
            }
        }

        // PORTED_RVA: 0x8c64c90
        private void EnsurePreviewTicking()
        {
            _previewLastTime = Time.realtimeSinceStartup;
            if (_previewItem == null)
            {
                _previewItem = schedule.Execute(OnPreviewTick).Every(16L).Until(IsPreviewIdle);
            }
        }

        // PORTED_RVA: 0x8c65184
        private bool IsPreviewIdle()
        {
            if (string.IsNullOrEmpty(_previewGroup) && !HasPlayingTween())
            {
                _previewItem = null;
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x8c651cc
        private void OnPreviewTick()
        {
            float now = Time.realtimeSinceStartup;
            float deltaTime = now - _previewLastTime;
            _previewLastTime = now;
            foreach (TweenGroup group in Groups)
            {
                group.PreviewTick(deltaTime);
            }
            if (!string.IsNullOrEmpty(_previewGroup) && !HasPlayingTween())
            {
                _previewIdleTime += deltaTime;
                if (_previewIdleTime >= 0.5f)
                {
                    PlayPreviewLoop(false);
                }
            }
        }

        // PORTED_RVA: 0x8c654ac
        private void OnAttachToPanel(AttachToPanelEvent evt)
        {
            BindGroups();
            if (IsEditorPanel())
            {
                RestartPreview();
            }
            else
            {
                AutoPlay();
                EnsureTicking();
            }
        }

        // PORTED_RVA: 0x8c654e4
        private void OnDetachFromPanel(DetachFromPanelEvent evt)
        {
            Stop();
            StopFrameTicking();
            if (_previewItem != null)
            {
                _previewItem.Pause();
            }
            _previewItem = null;
        }
    }
}
