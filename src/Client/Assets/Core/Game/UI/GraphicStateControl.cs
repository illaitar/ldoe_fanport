// PORTED_CLASS: Assets.Core.Game.UI.GraphicStateControl
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Assets.Core.Game.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public class GraphicStateControl : MonoBehaviour
    {
        [SerializeField]
        private CustomText _text;
        [SerializeField]
        private Image _background;
        [SerializeField]
        private int _state;
        [SerializeField]
        private GraphicState[] _states = new GraphicState[0];
        [SerializeField]
        private UnityEvent[] _onStateChanged = new UnityEvent[0];
        private RectTransform _rectTransform;

        // PORTED_RVA: 0x47fc1f8
        public CustomText TextMesh => _text;

        // PORTED_RVA: 0x47fc200
        public Image Background => _background;

        // PORTED_RVA: 0x47fc208
        public int State => _state;

        // PORTED_RVA: 0x47fc210
        // PORTED_RVA: 0x47fc228
        public string Text
        {
            get => _text.text;
            set => _text.text = value;
        }

        // PORTED_RVA: 0x47fc240
        private void Awake()
        {
            _rectTransform = (RectTransform)transform;
            SetState(_state);
        }

        // PORTED_RVA: 0x47fc368
        private void OnDestroy()
        {
            _rectTransform = null;
            _text = null;
            _background = null;
            _states = null;
        }

        // PORTED_RVA: 0x47fc2d8
        public void SetState(int state)
        {
            if (_states.Length == 0)
            {
                return;
            }

            _state = Mathf.Clamp(state, 0, _states.Length - 1);
            ApplyState(_states[_state]);
            if (_state < _onStateChanged.Length)
            {
                _onStateChanged[_state].Invoke();
            }
        }

        // PORTED_RVA: 0x47fc760
        public string GetCurrentStateName()
        {
            return _states.Length != 0 ? _states[_state].Name : null;
        }

        // PORTED_RVA: 0x47fc3b0
        public void ApplyState(GraphicState state)
        {
            if (_rectTransform == null)
            {
                _rectTransform = (RectTransform)transform;
            }

            if (_background != null)
            {
                _background.sprite = state.Sprite;
                if (state.SpriteMaterial != null)
                {
                    _background.material = state.SpriteMaterial;
                }

                if (state.SpriteColor != Color.clear)
                {
                    _background.SetPreparedColor(state.SpriteColor);
                }
            }

            if (_text != null)
            {
                if (state.Material != null)
                {
                    _text.material = state.Material;
                }

                _text.enableVertexGradient = state.UseGradient;
                _text.color = state.TextColor;
                _text.colorGradient = state.VertexGradient;
            }

            for (int i = 0; i < _states.Length; i++)
            {
                GraphicState s = _states[i];
                if (s.ExtraGameObject != null)
                {
                    s.ExtraGameObject.SetActive(false);
                }
            }

            if (state.ExtraGameObject != null)
            {
                state.ExtraGameObject.SetActive(true);
            }

            if (state.UseRectTransform)
            {
                _rectTransform.localPosition = state.LocalPosition;
                _rectTransform.anchorMin = state.AnchorMin;
                _rectTransform.anchorMax = state.AnchorMax;
                _rectTransform.anchoredPosition = state.AnchoredPosition;
                _rectTransform.sizeDelta = state.SizeDelta;
                _rectTransform.pivot = state.Pivot;
            }
        }

        // PORTED_RVA: 0x47fc7a8
        public void GrabImage(int state)
        {
            if (_states.Length == 0 || _background == null)
            {
                return;
            }

            GraphicState targetState = _states[Mathf.Clamp(state, 0, _states.Length - 1)];
            targetState.Sprite = _background.sprite;
            targetState.SpriteMaterial = _background.material;
            targetState.SpriteColor = _background.color;
        }

        // PORTED_RVA: 0x47fc8c0
        public void GrabTextMesh(int state)
        {
            if (_states.Length == 0 || _text == null)
            {
                return;
            }

            GraphicState targetState = _states[Mathf.Clamp(state, 0, _states.Length - 1)];
            targetState.Material = _text.material;
            targetState.UseGradient = _text.enableVertexGradient;
            targetState.TextColor = _text.color;
            targetState.VertexGradient = _text.colorGradient;
        }

        // PORTED_RVA: 0x47fc9e0
        public void GrabRectTransformState(int state)
        {
            if (_states.Length == 0)
            {
                return;
            }

            if (_rectTransform == null)
            {
                _rectTransform = (RectTransform)transform;
            }

            GraphicState targetState = _states[Mathf.Clamp(state, 0, _states.Length - 1)];
            targetState.LocalPosition = _rectTransform.localPosition;
            targetState.AnchorMin = _rectTransform.anchorMin;
            targetState.AnchorMax = _rectTransform.anchorMax;
            targetState.AnchoredPosition = _rectTransform.anchoredPosition;
            targetState.SizeDelta = _rectTransform.sizeDelta;
            targetState.Pivot = _rectTransform.pivot;
        }

        // PORTED_RVA: 0x47fcb80
        private void ApplyState()
        {
            if (_states.Length != 0)
            {
                Awake();
            }
        }

        // PORTED_RVA: 0x47fbcfc
        public GraphicStateControl()
        {
        }
    }
}
