// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.DogsAbilities.DogsPerksChanceContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Pets.DogsAbilities
{
    public class DogsPerksChanceContainer : MonoBehaviour
    {
        [SerializeField]
        private StateElementBase _chanceState;

        [SerializeField]
        private CustomText _chanceText;

        // PORTED_RVA: 0x4ef840c
        public void SetChanceState(int state)
        {
            _chanceState.State = state;
        }

        // PORTED_RVA: 0x4ef8428
        public void SetChanceText(string chanceText)
        {
            _chanceText.text = chanceText;
        }

        // PORTED_RVA: 0x4ef8440
        public DogsPerksChanceContainer()
        {
        }
    }
}
