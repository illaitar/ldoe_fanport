// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.ControlButtonGroup
using System;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    [Serializable]
    public class ControlButtonGroup
    {
        public Vector2 Direction;
        public TransportControlButtonController Controller;

        // PORTED_RVA: 0x4cead1c
        public ControlButtonGroup()
        {
        }
    }
}
