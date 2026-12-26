// PORTED_CLASS: Assets.Core.Game.Dialogs.Laboratory.TerminalSectorThreatController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Laboratory
{
    public class TerminalSectorThreatController : ControllerBase
    {
        [SerializeField]
        private Image _icon;
        [SerializeField]
        private CustomText _sectorNameElement;
        [SerializeField]
        private CustomText _threatDescriptionElement;
        [SerializeField]
        private StateGroup _iconStateGroup;

        // PORTED_RVA: 0x4ff23fc
        public void Init(string sectorName, string threatDescription, bool isActive, Sprite spriteItem = null)
        {
            _sectorNameElement.SetText(sectorName);
            _threatDescriptionElement.SetText(threatDescription);
            _iconStateGroup.State = isActive ? 1 : 0;
            if (spriteItem != null)
            {
                _icon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x4ff24e8
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4ff24ec
        public TerminalSectorThreatController()
        {
        }
    }
}
