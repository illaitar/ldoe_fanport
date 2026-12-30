// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.BaseTooltipView`1
namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public abstract class BaseTooltipView<T> : global::Assets.Core.Sync.Views.SimpleView, global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipView, global::System.IDisposable, global::Assets.Core.Game.Battle.Gui.Tooltips.IUguiTooltipView where T : global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipParams
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _rectTransform;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.CanvasGroup _canvasGroup;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.CoroutineTimerView _timer;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _expiringTimerTextLabel;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipConfig _tooltipConfig;
        private global::UnityEngine.Camera _uiCamera;
        private global::UnityEngine.RectTransform _parentCanvasRectTransform;
        private global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectCalculationController _tooltipRectCalculationController;

        // PORTED_RVA: 0x7f9d610
        public global::UnityEngine.RectTransform ContentRect => _rectTransform;

        // PORTED_RVA: 0x7f9d618
        // PORTED_RVA: 0x7f9d620
        public global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipParams Params { get; set; }

        // PORTED_RVA: 0x7f9d628
        public global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipConfig TooltipConfig => _tooltipConfig;

        // PORTED_RVA: 0x7f9d630
        public void Init(global::UnityEngine.Camera uiCamera, global::UnityEngine.RectTransform parentCanvasRect)
        {
            _expiringTimerTextLabel.text = string.Empty;
            _uiCamera = uiCamera;
            _parentCanvasRectTransform = parentCanvasRect;
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 0f;
            }
            gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x7f9d694
        // PORTED_RVA: 0x69b6b78
        public void Show(global::UnityEngine.Vector2 position, global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipParams parameters)
        {
            Params = parameters;
            gameObject.SetActive(true);
            _timer.StartTimer(global::Assets.Core.Game.Battle.Gui.Tooltip.TooltipManager.ShowDelay, () => ShowImmediate(position, parameters));
        }

        // PORTED_RVA: 0x7f9d7b0
        public void ShowImmediate(global::UnityEngine.Vector2 position, global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipParams parameters)
        {
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
            global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipConfig config = parameters.TooltipConfig != null ? parameters.TooltipConfig : _tooltipConfig;
            _tooltipRectCalculationController.Init(config);
            _canvasGroup.alpha = 1f;
            InnerShow((T)parameters);
            global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(_parentCanvasRectTransform, position, _uiCamera, out global::UnityEngine.Vector2 localPoint);
            global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);
            _rectTransform.anchoredPosition = _tooltipRectCalculationController.CalculateTooltip(_parentCanvasRectTransform, _rectTransform, localPoint);
        }

        // PORTED_RVA: 0x7f9da1c
        public void SetExpiringTimer(string expiringTimer)
        {
            _expiringTimerTextLabel.text = expiringTimer;
        }

        protected abstract void InnerShow(T tooltipParams);

        // PORTED_RVA: 0x7f9da34
        public void Hide()
        {
            _expiringTimerTextLabel.text = string.Empty;
            _canvasGroup.alpha = 0f;
            _timer.Stop();
            gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x7f9da8c
        public virtual void Dispose()
        {
            _expiringTimerTextLabel.Release();
        }

        // PORTED_RVA: 0x7f9daa4
        protected BaseTooltipView()
        {
            _tooltipRectCalculationController = new global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectCalculationController();
        }
    }
}
