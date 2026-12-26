// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapUI.Buttons.GuildButton.GuildButtonContainer
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap.MapUI.Buttons.GuildButton
{
    public class GuildButtonContainer : PushButtonContainer
    {
        [Header("---GuildButtonContainer---")]
        public GameObject NotificationGo;

        public CustomText NotificationLabel;

        // PORTED_RVA: 0x4853e10
        public GuildButtonContainer()
        {
        }
    }
}
