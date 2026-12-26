// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventNpcReputation.EventNpcExchangeContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.EventNpcReputation
{
    public class EventNpcExchangeContainer : MonoBehaviour
    {
        public Localize TitleLabelText;
        [Space]
        public StackDropController StackDropController;
        [Space]
        public CounterAnimation Counter;
        public SpriteFeelAnimation AnimatedBar;
        [Space]
        public CustomText[] Hints;
        [Space]
        public EventNpcExchangeCellController[] ExchangeCells;
        public CustomText LevelLabel;

        // PORTED_RVA: 0x50dbdb0
        public void SetTitleLabel(string titleLabelTerm)
        {
            if (!string.IsNullOrEmpty(titleLabelTerm))
            {
                TitleLabelText.Term = titleLabelTerm;
            }
        }

        // PORTED_RVA: 0x50dbdfc
        public EventNpcExchangeContainer()
        {
        }
    }
}
