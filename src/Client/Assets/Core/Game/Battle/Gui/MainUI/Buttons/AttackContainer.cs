// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.AttackContainer
using Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class AttackContainer : PushButtonContainer
    {
        public Image IconSprite;
        public Image DurabilitySprite;
        public Image MaxDurabilitySprite;
        public Image BrokenDurabilitySprite;
        public BattlerAttackController Button;
        [Space]
        public Sprite DefaultIconSprite;
        public Color DefaultColor;

        // PORTED_RVA: 0x4d05184
        public AttackContainer()
        {
            DefaultColor = Color.white;
        }
    }
}
