// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.CalendarButton.CalendarButtonController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items;
using Assets.Core.Manager.ModelViews;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.CalendarButton
{
    public class CalendarButtonController : UiPushButtonController
    {
        private CalendarButtonContainer _calendarContainer;

        // PORTED_RVA: 0x4d16834
        public override string KeyId => "calendar_button";

        // PORTED_RVA: 0x4d16874
        private CalendarButtonContainer CalendarButtonContainer
        {
            get
            {
                if (_calendarContainer == null)
                {
                    _calendarContainer = (CalendarButtonContainer)Container;
                }
                return _calendarContainer;
            }
        }

        // PORTED_RVA: 0x4d1690c
        protected override void OnInit()
        {
            UpdateNotifications();
            Manager.Player.EventCalendar.EventChanged += OnEventCalendarChanged;
        }

        // PORTED_RVA: 0x4d16a30
        private void OnEventCalendarChanged(IEventCalendarItemModel obj)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4d16a34
        protected override void OnSetButtonEnable(bool state)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4d169b0
        private void UpdateNotifications()
        {
            if (EnableStatusListener.UiEnabled)
            {
                CalendarButtonContainer.NotificationBubble.Draw(GetCalendarNotificationsAmount(), false);
            }
            else
            {
                CalendarButtonContainer.NotificationBubble.Draw(0, false);
            }
        }

        // PORTED_RVA: 0x4d16a38
        private int GetCalendarNotificationsAmount()
        {
            return GetNotificationsEventAmount() + GetUnclaimedRewardsAmount();
        }

        // PORTED_RVA: 0x4d16b90
        private int GetUnclaimedRewardsAmount()
        {
            return Manager.Player.EventCalendar.GetVisibleEvents()
                .Sum(currentEvent => currentEvent.GetRewardsNotificationState() ? currentEvent.GetUnclaimedRewardsAmount() : 0);
        }

        // PORTED_RVA: 0x4d16a64
        private int GetNotificationsEventAmount()
        {
            return Manager.Player.EventCalendar.GetVisibleEvents()
                .Count(currentEvent => currentEvent.GetNewNotificationState());
        }

        // PORTED_RVA: 0x4d16cbc
        protected override void StateDeactivated()
        {
            Manager.SoundManager.PlaySound("sounds/interface/main_click");
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("season", new Dictionary<string, object>
            {
                { "start_tab", "calendar" }
            }));
            Manager.ModelView.DialogsModel.AddActionOnHiddenCurrentDialog(OnHide);
        }

        // PORTED_RVA: 0x4d16eb8
        private void OnHide(string dialogId)
        {
            Manager.ModelView.DialogsModel.RemoveActionOnHiddenCurrentDialog(OnHide);
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4d16f54
        protected override void OnDispose()
        {
            Manager.Player.EventCalendar.EventChanged -= OnEventCalendarChanged;
        }

        // PORTED_RVA: 0x4d16ff0
        public CalendarButtonController()
        {
        }
    }
}
