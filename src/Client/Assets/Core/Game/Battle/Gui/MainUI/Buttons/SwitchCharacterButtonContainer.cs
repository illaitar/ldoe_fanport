// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.SwitchCharacterButtonContainer
using System.Collections;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class SwitchCharacterButtonContainer : PushButtonContainer
    {
        public enum CharacterType
        {
            Single = 0,
            Sync = 1,
        }

        public CharacterType characterType;
        public CameraDrag CameraDrag;
        public GameObject maleLeft;
        public GameObject femaleLeft;
        public GameObject maleRight;
        public GameObject femaleRight;
        public Animation highlightAnimation;
        public float highlightDelay = 2f;

        // PORTED_RVA: 0x4d0c0b8
        // PORTED_RVA: 0x4d0c0c0
        public bool IsHighlighted { get; private set; }

        // PORTED_RVA: 0x4d0bfbc
        public void EnableHighlight()
        {
            StopAllCoroutines();
            IsHighlighted = true;
            StartCoroutine(HighlightCoroutine());
        }

        // PORTED_RVA: 0x4d0c05c
        private void OnEnable()
        {
            if (IsHighlighted)
            {
                StartCoroutine(HighlightCoroutine());
            }
        }

        // PORTED_RVA: 0x4d0c088
        private void OnDisable()
        {
            StopAllCoroutines();
        }

        // PORTED_RVA: 0x4d0bff0
        private IEnumerator HighlightCoroutine()
        {
            while (true)
            {
                highlightAnimation.Play();
                yield return new WaitForSeconds(highlightDelay);
            }
        }

        // PORTED_RVA: 0x4d0c0c8
        public SwitchCharacterButtonContainer()
        {
        }
    }
}
