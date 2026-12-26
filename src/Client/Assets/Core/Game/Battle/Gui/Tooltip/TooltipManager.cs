// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltip.TooltipManager
using Assets.Core.Game.Battle.Gui.Tooltips;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Battle.Gui.Tooltip
{
    public class TooltipManager
    {
        public const float ShowDelay = 0.2f;
        private readonly GameManager _gameManager;
        private readonly ITooltipViewProvider _viewProvider;
        private ITooltipView _currentShown;
        private SecondsRateModelView _secondRate;

        // PORTED_RVA: 0x4c92d78
        public ITooltipView CurrentShown => _currentShown;

        // PORTED_RVA: 0x4c92d80
        public TooltipManager(GameManager gameManager, ITooltipViewProvider viewProvider)
        {
            _gameManager = gameManager;
            _viewProvider = viewProvider;
            _secondRate = _gameManager.ModelView.SecondsRate;
        }

        // PORTED_RVA: 0x4c92df4
        public void Init()
        {
            _gameManager.ModelView.TooltipModelView.EventShowTooltip += ShowTooltip;
            _gameManager.ModelView.TooltipModelView.EventHideTooltip += HideTooltip;
        }

        // PORTED_RVA: 0x4c92ef8
        private void ShowTooltip(Vector2 position, ITooltipParams tooltipParams, bool immediate)
        {
            if (_currentShown != null)
            {
                return;
            }

            var view = GetTooltipView(tooltipParams);
            if (immediate)
            {
                view.ShowImmediate(position, tooltipParams);
            }
            else
            {
                view.Show(position, tooltipParams);
            }

            _currentShown = view;
            if (tooltipParams.IsExpiring)
            {
                ShowExpiringTimer();
                _secondRate.OnTick += ShowExpiringTimer;
            }
        }

        // PORTED_RVA: 0x4c93274
        private void ShowExpiringTimer()
        {
            if (_currentShown == null)
            {
                return;
            }

            var tooltipParams = _currentShown.Params;
            var remaining = tooltipParams.ExpiringTs - _gameManager.TsNow.Now;
            if (remaining < 0.0)
            {
                HideTooltip();
                return;
            }

            var timeStr = TextHelper.ParsTime(remaining, true);
            _currentShown.SetExpiringTimer(string.Format(tooltipParams.ExpiringText, timeStr));
        }

        // PORTED_RVA: 0x4c93138
        private ITooltipView GetTooltipView(ITooltipParams tooltipParams)
        {
            return _viewProvider.TryGetView(tooltipParams.Type, out var view) ? view : null;
        }

        // PORTED_RVA: 0x4c93568
        private void HideTooltip()
        {
            if (_currentShown != null)
            {
                _currentShown.Hide();
                _currentShown = null;
            }

            _secondRate.OnTick -= ShowExpiringTimer;
        }

        // PORTED_RVA: 0x4c93684
        public void Dispose()
        {
            _gameManager.ModelView.TooltipModelView.EventShowTooltip -= ShowTooltip;
            _gameManager.ModelView.TooltipModelView.EventHideTooltip -= HideTooltip;
            _secondRate.OnTick -= ShowExpiringTimer;
            HideTooltip();
        }
    }
}
