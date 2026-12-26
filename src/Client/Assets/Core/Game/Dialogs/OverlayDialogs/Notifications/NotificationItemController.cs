// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Notifications.NotificationItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.Notifications.Containers;
using Assets.Core.Manager;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Notifications
{
    public class NotificationItemController : ControllerBase
    {
        public NotificationItemContainer Container;
        private GameManager _manager;
        private string _category;
        private string _description;
        private bool _currentValue;

        // PORTED_RVA: 0x4f7f698
        public void Init(GameManager manager, string category, string description)
        {
            _manager = manager;
            _category = category;
            _description = description;
            UpdateState();
            Container.Toggle.onValueChanged.AddListener(OnValueChanged);
            CallInited();
        }

        // PORTED_RVA: 0x4f7f9d4
        private void OnValueChanged(bool value)
        {
            if (_currentValue != value)
            {
                _currentValue = value;
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
            }
        }

        // PORTED_RVA: 0x4f7fa50
        public void Apply()
        {
            _manager.NotificationsManager.SetNotificationCategoryEnabled(_category, _currentValue);
        }

        // PORTED_RVA: 0x4f7f79c
        public void UpdateState()
        {
            if (!InitedController)
            {
                Container.gameObject.SetActive(false);
                return;
            }

            Container.gameObject.SetActive(true);
            Container.Description.text = LocalizationManager.GetTermTranslation(_description, true, 0, true, false, null, null, true);
            _currentValue = _manager.NotificationsManager.Enabled && _manager.NotificationsManager.CheckNotificationCategoryEnabled(_category);
            Container.Toggle.isOn = _currentValue;
        }

        // PORTED_RVA: 0x4f7fb2c
        public override void Dispose()
        {
            Container.Toggle.onValueChanged.RemoveListener(OnValueChanged);
        }

        // PORTED_RVA: 0x4f7fbe4
        public NotificationItemController()
        {
        }
    }
}
