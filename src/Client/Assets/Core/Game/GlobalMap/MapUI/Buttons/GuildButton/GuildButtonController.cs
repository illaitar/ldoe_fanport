// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapUI.Buttons.GuildButton.GuildButtonController
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users;
using Extensions;
using LdoeClient.Models.Chat;

namespace Assets.Core.Game.GlobalMap.MapUI.Buttons.GuildButton
{
    public class GuildButtonController : UiPushButtonController
    {
        private GuildButtonContainer _chatContainer;

        private GlobalMapController _globalMapController;

        private IChatsModel _chatsModel;

        private IChatModel _allChatModel;

        private Player _player;

        // PORTED_RVA: 0x4853e18
        public override string KeyId => "map_chat_button";

        // PORTED_RVA: 0x4853e58
        public override string InputActionId => "General/Chat";

        // PORTED_RVA: 0x4853e98
        protected override void OnInit()
        {
            _chatContainer = (GuildButtonContainer)Container;
            _globalMapController = (GlobalMapController)SceneController;
            _player = Manager.Player;
            if (!Manager.SyncGameManager.IsInited)
            {
                _chatContainer.NotificationGo.SetSafeActive(false);
                return;
            }
            _chatsModel = Manager.SyncGameManager.Models.ChatsModel;
            _allChatModel = Manager.SyncGameManager.Models.ChatsModel.GetAllChat();
            _allChatModel.NewMessagesCountUpdated += OnUpdated;
            UpdateNewMessages();
        }

        // PORTED_RVA: 0x48543d0
        private void OnUpdated()
        {
            UpdateNewMessages();
        }

        // PORTED_RVA: 0x48542b0
        private void UpdateNewMessages()
        {
            int getNewMessagesCount = _chatsModel.GetNewMessagesCount;
            _chatContainer.NotificationGo.SetSafeActive(getNewMessagesCount != 0);
            string text = getNewMessagesCount.ToString();
            if (_chatContainer.NotificationLabel.text != text)
            {
                _chatContainer.NotificationLabel.text = text;
            }
        }

        // PORTED_RVA: 0x48543d4
        protected override void StateDeactivated()
        {
            if (Manager.SyncGameManager.IsInited && _globalMapController.SideContainerController.IsShown)
            {
                return;
            }
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            Manager.ModelView.DialogsModel.Dialogs.HideDialog();
            if (Manager.SyncGameManager.IsInited)
            {
                _globalMapController.SideContainerController.Activate();
                _globalMapController.SideContainerController.Show(string.Empty);
            }
            Manager.AnalyticsManager.ChatClick();
        }

        // PORTED_RVA: 0x4854514
        protected override void OnDispose()
        {
            if (_allChatModel != null)
            {
                _allChatModel.NewMessagesCountUpdated -= OnUpdated;
            }
        }

        // PORTED_RVA: 0x4854614
        public GuildButtonController()
        {
        }
    }
}
