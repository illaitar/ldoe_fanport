// PORTED_CLASS: Client.UI.Common.ResourceView.StatLabelComponent
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.UI.Common.ResourceView;
using Extensions;
using TMPro;
using Assets.Core.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Client.UI.Common.ResourceView
{
    public class StatLabelComponent : MonoBehaviour, IResourceView, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler
    {
        [SerializeField]
        private Animation _animationStat;

        [SerializeField]
        private CustomText _amountStat;

        [SerializeField]
        private Image _iconStat;

        [SerializeField]
        private RectTransform _cacheAmountTransfrom;

        [SerializeField]
        private Color _decreaseColor;

        [SerializeField]
        private Color _increaseColor;

        [SerializeField]
        private bool _needResetPosition = true;

        private Vector3 _defaultPosition;
        private Vector3 _defaultScale;
        private Quaternion _defaultRotation;
        private Color _defaultTextColor;
        private Color _defaultIconColor;
        private bool _isTooltipInited;
        private bool _useLocalization;
        private TooltipModelView _tooltipModelView;
        private string _tooltipCaption;
        private string _tooltipDescription;

        // PORTED_RVA: 0x4a150cc
        private void Awake()
        {
            InitCache();
        }

        // PORTED_RVA: 0x4a150d0
        public void InitCache()
        {
            if (_needResetPosition)
            {
                _defaultPosition = _cacheAmountTransfrom.localPosition;
            }
            _defaultScale = _cacheAmountTransfrom.localScale;
            _defaultRotation = _cacheAmountTransfrom.localRotation;
            _defaultTextColor = _amountStat.color;
            _defaultIconColor = _iconStat.color;
        }

        // PORTED_RVA: 0x4a15164
        public void InitialDraw(string text, Sprite icon)
        {
            InitCache();
            _amountStat.text = text;
            if (icon != null)
            {
                _iconStat.sprite = icon;
            }
        }

        // PORTED_RVA: 0x4a15218
        public void InitTooltip(GameManager manager, string caption, string description, bool useLocalization)
        {
            _tooltipModelView = manager.ModelView.TooltipModelView;
            _tooltipCaption = caption;
            _tooltipDescription = description;
            _useLocalization = useLocalization;
            _isTooltipInited = true;
        }

        // PORTED_RVA: 0x4a1528c
        public void Draw(string text, bool isGrow)
        {
            Reset();
            _amountStat.text = text;
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(ShowAnimation(isGrow ? _increaseColor : _decreaseColor));
            }
        }

        // PORTED_RVA: 0x4a153d0
        private IEnumerator ShowAnimation(Color color)
        {
            _amountStat.color = color;
            _iconStat.SetPreparedColor(color);
            _animationStat.Play("Stats_Show");
            while (_animationStat.isPlaying)
            {
                yield return new WaitForEndOfFrame();
            }
            _amountStat.color = _defaultTextColor;
            _iconStat.SetPreparedColor(_defaultIconColor);
        }

        // PORTED_RVA: 0x4a1533c
        public void Reset()
        {
            StopAllCoroutines();
            if (_needResetPosition)
            {
                _cacheAmountTransfrom.localPosition = _defaultPosition;
            }
            _cacheAmountTransfrom.localScale = _defaultScale;
            _cacheAmountTransfrom.localRotation = _defaultRotation;
            _amountStat.color = _defaultTextColor;
            _iconStat.SetPreparedColor(_defaultIconColor);
        }

        // PORTED_RVA: 0x4a1548c
        private void OnEnable()
        {
            Reset();
        }

        // PORTED_RVA: 0x4a15490
        private void OnDisable()
        {
            Reset();
        }

        // PORTED_RVA: 0x4a15494
        public void SetIntAmount(int amount)
        {
            _amountStat.text = amount.ToString();
        }

        // PORTED_RVA: 0x4a154d4
        public void SetFloatAmount(float amount)
        {
            _amountStat.text = string.Format("{0:F1}", amount);
        }

        // PORTED_RVA: 0x4a15568
        public void SetIntAnimationAmount(int amount, bool isIncrease)
        {
            Draw(amount.ToString(), isIncrease);
        }

        // PORTED_RVA: 0x4a155a4
        public void SetFloatAnimationAmount(float amount, bool isIncrease)
        {
            Draw(string.Format("{0:F1}", amount), isIncrease);
        }

        // PORTED_RVA: 0x4a15640
        public void OnPointerUp(PointerEventData eventData)
        {
            if (_isTooltipInited)
            {
                _tooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x4a15664
        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_isTooltipInited)
            {
                return;
            }
            RectTransform rectTransform = transform as RectTransform;
            if (rectTransform == null)
            {
                return;
            }
            Vector2 upOffset = Vector3.up * (rectTransform.rect.height * 0.5f);
            Vector3 offset = new Vector3(upOffset.x, upOffset.y, -750f);
            if (_useLocalization)
            {
                _tooltipModelView.ShowTooltip(_tooltipCaption, _tooltipDescription, rectTransform.position, offset, true);
            }
            else
            {
                _tooltipModelView.ShowTranslatedTooltip(_tooltipCaption, _tooltipDescription, rectTransform.position, offset);
            }
        }

        // PORTED_RVA: 0x4a15834
        public StatLabelComponent()
        {
        }
    }
}
