using Assets.Core.Any;
using Assets.Core.Manager;
using Client.UI.Common.TabView.View;
using LdoeClient.Utils;

namespace Client.UI.Common.TabView
{
    public class TabViewController : BaseCoreController
    {
        private const int _notificationShowDelay = 1;

        private readonly GameManager _manager;
        private readonly Selection<string> _selection;
        private readonly ITabView _tabView;
        private readonly ITabViewModel _model;
        private bool _isActive;

        public TabViewController(GameManager manager, ITabView tabView, ITabViewModel model, Selection<string> selection)
        {
            _manager = manager;
            _selection = selection;
            _tabView = tabView;
            _model = model;
        }

        protected override void OnActivate()
        {
            _tabView.SetActive(true);
            _tabView.SetImage(_model.GetIcon(_manager));
            _isActive = _model.IsActive(_manager.Player);
            _tabView.SetBlocked(!_isActive);
            SetCompleted();
            UpdateNotification();
            _tabView.TabClicked += OnClick;
            _selection.Selected += OnItemSelected;
            _model.Changed += OnChanged;
        }

        private void OnChanged()
        {
            _isActive = _model.IsActive(_manager.Player);
            _tabView.SetBlocked(!_isActive);
            if (_isActive)
            {
                _tabView.SetSelected(_selection.Item == _model.Id);
            }
            SetCompleted();
            UpdateNotification();
        }

        private void OnClick()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
            if (!_isActive)
            {
                ShowInactiveTooltip(_model.GetInactiveTooltipContent(_manager.Player));
                return;
            }
            if (_selection.Item != _model.Id)
            {
                _selection.Item = _model.Id;
            }
        }

        private void ShowInactiveTooltip(string tooltipContentLabel)
        {
            if (string.IsNullOrEmpty(tooltipContentLabel))
            {
                return;
            }
            _manager.ModelView.TooltipModelView.ShowTabTooltip(tooltipContentLabel, _tabView.GetScreenPosition(), _model.TooltipConfig);
            _manager.ModelView.TooltipModelView.HideDelayedTooltip(_notificationShowDelay);
        }

        private void OnItemSelected(Selection<string> selection, string oldItem, string newItem)
        {
            SetSelected(newItem == _model.Id);
        }

        private void SetSelected(bool selected)
        {
            if (!_isActive)
            {
                return;
            }
            _tabView.SetSelected(selected);
            if (selected)
            {
                _model.SetSelected();
            }
            UpdateNotification();
        }

        private void UpdateNotification()
        {
            if (_isActive)
            {
                _tabView.DrawNotification(_model.HasNew(), _model.GetNotificationsCount(), false);
            }
        }

        private void SetCompleted()
        {
            _tabView.SetCompleted(_model.IsCompleted());
        }

        protected override void OnDeactivate()
        {
            _selection.Selected -= OnItemSelected;
            _selection.Selected -= OnItemSelected;
            _model.Changed -= OnChanged;
        }
    }
}
