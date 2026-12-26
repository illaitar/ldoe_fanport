// PORTED_CLASS: Assets.Core.Game.Dialogs.SettingsDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.OverlayDialogs.Recording;
using Assets.Core.Game.UI;
using Assets.Core.Game.UI.State;
using Client.UI.Common.ClickHoldController;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public sealed class SettingsDialogContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        [Space]
        public Button DiscordButton;
        public Button VkontakteButton;
        public Button FacebookButton;
        public StateElementBase SocialButtonsState;
        public Button DevBlogButton;
        [Space]
        public GameObject GooglePlayButtonGo;
        public Button GooglePlayButton;
        public Localize GooglePlayButtonLocalize;
        [Space]
        public GameObject GCButtonGo;
        public Button GCButton;
        public Localize GCButtonLocalize;
        [Space]
        public GameObject HuaweiButtonGo;
        public Button HuaweiButton;
        public Localize HuaweiButtonLocalize;
        [Space]
        public Button CancelButton;
        public Button UIDButton;
        public Button LicenseButton;
        [Space]
        public SupportButtonContainer SupportButtonContainer;
        [Space]
        public ToggleButtonContainer MusicToggle;
        public ToggleButtonContainer SoundToggle;
        public GraphicStateToggleController QualityToggle;
        [Space]
        public GameObject FpsButtonGo;
        public DoubleStateToggleController FpsToggle;
        public GuiClickController FpsToggleShowButton;
        [Space]
        public CustomText UIDLabel;
        [Space]
        public CustomText ServerNameLabel;
        public Localize ServerNameLabelLocalize;
        [Space]
        public UIDropdown Dropdown;
        public ScrollRect DropdownScrollRect;
        [Space]
        public CustomText StatesLabel;
        public AlphaAnimation AlphaAnimation;
        [Space]
        public RecordingController Recording;
        [Space]
        public Button NotificationsButton;
        [Space]
        public GameObject KeyboardControlPanelGo;
        public DoubleStateToggleController KeyboardSettingsDoubleToggle;
        [Space]
        public BikeControlsSettingsController BikeControlsSettingsController;
        [Space]
        public Button NewsButton;
        public GameObject NewsButtonGo;
        public GameObject NewsNotification;
        [Space]
        public Button TermsAndPrivacyButton;
        [Space]
        public Sprite BlueButtonBackground;
        public Sprite LightBlueButtonBackground;
        [Space]
        public Button KefirIdButton;
        public Localize KefirIdButtonLocalize;
        public Button KefirIdLogoutButton;
        public GameObject KefirIdRewardSticker;
        public Button KefirIdRewardStickerButton;

        // PORTED_RVA: 0x4d3424c
        public SettingsDialogContainer()
        {
        }
    }
}
