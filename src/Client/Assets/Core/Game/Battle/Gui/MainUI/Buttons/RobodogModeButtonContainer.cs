// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.RobodogModeButtonContainer
using System.Collections;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class RobodogModeButtonContainer : PushButtonContainer
    {
        [Space]
        [SerializeField]
        private StateElementBase _modeState;
        [SerializeField]
        private Image _energyFill;
        [Space]
        [SerializeField]
        private GameObject _hintRoot;
        [SerializeField]
        private CustomText _hintText;
        [SerializeField]
        private float _hintDuration = 3f;
        private Coroutine _hintRoutine;

        // PORTED_RVA: 0x4d09898
        public void SetFollowMode(bool isFollowMode)
        {
            _modeState.State = isFollowMode ? 0 : 1;
        }

        // PORTED_RVA: 0x4d098bc
        public void SetEnergy(float amount, float max)
        {
            _energyFill.fillAmount = Mathf.Clamp01(max > 0f ? amount / max : 0f);
        }

        // PORTED_RVA: 0x4d098fc
        public void ShowHint(string text)
        {
            _hintText.text = text;
            _hintRoot.SetActive(true);
            if (_hintRoutine != null)
            {
                StopCoroutine(_hintRoutine);
            }

            _hintRoutine = StartCoroutine(HideHintRoutine());
        }

        // PORTED_RVA: 0x4d099e4
        public void HideHint()
        {
            if (_hintRoutine != null)
            {
                StopCoroutine(_hintRoutine);
                _hintRoutine = null;
            }

            _hintRoot.SetActive(false);
        }

        // PORTED_RVA: 0x4d09978
        private IEnumerator HideHintRoutine()
        {
            yield return new WaitForSeconds(_hintDuration);
            _hintRoot.SetActive(false);
            _hintRoutine = null;
        }

        // PORTED_RVA: 0x4d09a60
        public RobodogModeButtonContainer()
        {
        }
    }
}
