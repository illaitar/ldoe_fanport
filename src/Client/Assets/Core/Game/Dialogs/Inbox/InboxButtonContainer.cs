// PORTED_CLASS: Assets.Core.Game.Dialogs.Inbox.InboxButtonContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inbox
{
    public class InboxButtonContainer : PushButtonContainer
    {
        public Button Button;
        public GameObject AnimationGo;
        public GameObject NotifyGo;
        public CustomText NotifyText;

        // PORTED_RVA: 0x4ff6930
        public InboxButtonContainer()
        {
        }
    }
}
