// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.CommunicationUiSlot
using System;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    [Serializable]
    public sealed class CommunicationUiSlot
    {
        public GameObject RootGo;
        public Image Icon;
        public CustomText Amount;
        public StateElementBase State;

        // PORTED_RVA: 0x4cba458
        public CommunicationUiSlot()
        {
        }
    }
}
