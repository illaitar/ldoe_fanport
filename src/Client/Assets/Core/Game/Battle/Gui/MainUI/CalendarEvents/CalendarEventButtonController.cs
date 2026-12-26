// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents.CalendarEventButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents
{
    public class CalendarEventButtonController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents.CalendarEventButtonContainer _container;
        private readonly global::Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items.IEventCalendarItemModel _eventModel;
        private readonly global::Assets.Core.UI.Common.TimerView.TimerViewController _timer;

        // PORTED_RVA: 0x4cf2408
        public CalendarEventButtonController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents.CalendarEventButtonContainer container, global::Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items.IEventCalendarItemModel eventModel)
        {
            _manager = manager;
            _container = container;
            _eventModel = eventModel;
            var timer = new global::Assets.Core.UI.Common.TimerView.Timers.CalendarEventTimer(_manager.Player, eventModel);
            var formatter = new global::Assets.Core.UI.Common.TimerView.Formatters.SimpleTimerViewFormatter();
            _timer = new global::Assets.Core.UI.Common.TimerView.TimerViewController(_manager, timer, _container.Timer, formatter, null, false);
        }

        // PORTED_RVA: 0x4cf2564
        protected override void OnActivate()
        {
            _timer.Activate();
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x4cf2878
        protected override void OnDeactivate()
        {
            Detach();
            _timer.Deactivate();
            _container.gameObject.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4cf271c
        private void Attach()
        {
            _eventModel.Changed += OnEventChanged;
            _container.EventButton.onClick.AddListener(OnClick);
        }

        // PORTED_RVA: 0x4cf28b8
        private void Detach()
        {
            _eventModel.Changed -= OnEventChanged;
            _container.EventButton.onClick.RemoveListener(OnClick);
        }

        // PORTED_RVA: 0x4cf2a18
        private void OnClick()
        {
            var param = new global::System.Collections.Generic.Dictionary<string, object>
            {
                { "start_tab", "calendar" },
                { "event_id", _eventModel.Description.Id }
            };
            _manager.ModelView.DialogsModel.ShowDialogAsync(new global::Assets.Core.Manager.ModelViews.DialogParams("season", param), false);
            _manager.AnalyticsManager.CustomTrack(true, true, "event_calendar", "switch_from_hud", _eventModel.Description.Id, 1, "", null);
        }

        // PORTED_RVA: 0x4cf2de0
        private void OnEventChanged(global::Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items.IEventCalendarItemModel eventModel)
        {
            UpdateNotification();
        }

        // PORTED_RVA: 0x4cf2de4
        private void UpdateNotification()
        {
            _container.NotificationView.Draw(_eventModel.GetUnclaimedRewardsAmount(), _eventModel.GetNewNotificationState());
        }

        // PORTED_RVA: 0x4cf2594
        private void UpdateView()
        {
            _container.gameObject.SetSafeActive(true);
            _container.EventIcon.sprite = _manager.LoadManager.GetSprite(_eventModel.Description.ButtonIcon);
            UpdateNotification();
        }
    }
}
