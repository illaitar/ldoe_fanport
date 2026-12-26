// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.CompanionHudButtonContainer
using System.Collections;
using System.Globalization;
using Assets.Core.Any.PrefabInstanceVariantSelector;
using Assets.Core.Game.Battle.Gui.MainUI.Dpad;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Entity;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class CompanionHudButtonContainer : PushButtonContainer
    {
        private const int CancelZoneIdleState = 0;
        private const int CancelZoneHoverState = 1;

        [Space]
        [SerializeField]
        private Image _icon;
        [SerializeField]
        private Image _fill;
        [SerializeField]
        private GameObject _lock;
        [Space]
        [SerializeField]
        private StateGroup _states;
        [SerializeField]
        private StateGroup _energyStates;
        [SerializeField]
        private CustomText _energyText;
        [SerializeField]
        private CustomText _restoreText;
        [SerializeField]
        private CanvasGroup _restoreGroup;
        [Space]
        [SerializeField]
        private GameObject _hintRoot;
        [SerializeField]
        private Localize _hintLocalize;
        [SerializeField]
        private float _hintDuration = 3f;
        [Space]
        [SerializeField]
        private Animation _pressAnimation;
        [Space]
        [SerializeField]
        private PrefabVariantSelector _dpadControllerSelector;
        [Space]
        [SerializeField]
        private RectTransform _cancelZone;
        [SerializeField]
        private StateGroup _cancelZoneStates;

        private Coroutine _hintRoutine;
        private QuickButtonDpadController _dpadController;
        private int _state = -1;
        private string _stateName;
        private string _energyState;
        private int _energy = -1;
        private int _maxEnergy = -1;
        private int _restoreCount = -1;

        // PORTED_RVA: 0x4d038bc
        public RectTransform CancelZone => _cancelZone;

        // PORTED_RVA: 0x4cffad4
        public QuickButtonDpadController InitDpad(EntityContext context)
        {
            if (_dpadControllerSelector == null)
            {
                return null;
            }

            _dpadController = _dpadControllerSelector.Select<QuickButtonDpadController>(context);
            SetDpadVisible(false);
            return _dpadController;
        }

        // PORTED_RVA: 0x4d015e0
        public void SetDpadVisible(bool visible)
        {
            if (_dpadController == null)
            {
                return;
            }

            _dpadController.gameObject.SetActive(visible);
            SetDpadStick(Vector2.zero);
        }

        // PORTED_RVA: 0x4d00a74
        public void SetDpadStick(Vector2 stick)
        {
            if (_dpadController == null)
            {
                return;
            }

            DpadContainer dpadContainer = _dpadController.DpadContainer;
            float radius = dpadContainer.DpadTransform.sizeDelta.x * 0.5f;
            dpadContainer.JoystickTransform.anchoredPosition = stick * radius;
        }

        // PORTED_RVA: 0x4d016c0
        public void SetCancelZoneVisible(bool visible)
        {
            if (_cancelZone == null)
            {
                return;
            }

            _cancelZone.gameObject.SetActive(visible);
            if (_cancelZoneStates != null)
            {
                _cancelZoneStates.State = CancelZoneIdleState;
            }
        }

        // PORTED_RVA: 0x4d00c38
        public void SetCancelZoneHighlighted(bool highlighted)
        {
            if (_cancelZoneStates != null)
            {
                _cancelZoneStates.State = highlighted ? CancelZoneHoverState : CancelZoneIdleState;
            }
        }

        // PORTED_RVA: 0x4d038c4
        public void SetIcon(Sprite sprite)
        {
            _icon.sprite = sprite;
        }

        // PORTED_RVA: 0x4d030d8
        public void SetFill(float value)
        {
            if (_fill != null)
            {
                _fill.fillAmount = Mathf.Clamp01(value);
            }
        }

        // PORTED_RVA: 0x4d038dc
        public void SetLocked(bool locked)
        {
            if (_lock != null)
            {
                _lock.SetActive(locked);
            }
        }

        // PORTED_RVA: 0x4d03974
        public void SetContentVisible(bool visible)
        {
            float alpha = visible ? 1f : 0f;
            if (Mathf.Approximately(Group.alpha, alpha) && Group.blocksRaycasts == visible)
            {
                return;
            }

            Group.alpha = alpha;
            Group.blocksRaycasts = visible;
            Group.interactable = visible;
        }

        // PORTED_RVA: 0x4d0301c
        public void SetState(int state)
        {
            if (_states == null || _state == state)
            {
                return;
            }

            _state = state;
            _stateName = null;
            _states.State = state;
        }

        // PORTED_RVA: 0x4d03a90
        public void SetState(string state)
        {
            if (_states == null || state == _stateName)
            {
                return;
            }

            _stateName = state;
            _state = -1;
            _states.SetState(state);
        }

        // PORTED_RVA: 0x4d03b58
        public void SetEnergyState(string state)
        {
            if (_energyStates == null || state == _energyState)
            {
                return;
            }

            _energyState = state;
            _energyStates.SetState(state);
        }

        // PORTED_RVA: 0x4d03184
        public void SetEnergy(double energy, double maxEnergy = 0d)
        {
            int e = (int)energy;
            int max = (int)maxEnergy;
            if (_energyText == null || (e == _energy && max == _maxEnergy))
            {
                return;
            }

            _energy = e;
            _maxEnergy = max;
            _energyText.text = max > 0
                ? string.Concat(e.ToString(CultureInfo.InvariantCulture), "/", max.ToString(CultureInfo.InvariantCulture))
                : e.ToString(CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x4d02c5c
        public void SetRestoreCount(double count)
        {
            int value = (int)count;
            if (_restoreText == null || value == _restoreCount)
            {
                return;
            }

            _restoreCount = value;
            _restoreText.text = value.ToString(CultureInfo.InvariantCulture);
            if (_restoreGroup != null)
            {
                _restoreGroup.alpha = value > 0 ? 1f : 0f;
            }
        }

        // PORTED_RVA: 0x4d03c18
        public void PlayPress()
        {
            if (_pressAnimation == null)
            {
                return;
            }

            _pressAnimation.Stop();
            _pressAnimation.Play();
        }

        // PORTED_RVA: 0x4d03cac
        public void ReleasePress()
        {
            if (_pressAnimation == null)
            {
                return;
            }

            _pressAnimation.Stop();
            RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x4d03d7c
        public void ShowHint(string term)
        {
            if (string.IsNullOrEmpty(term) || !isActiveAndEnabled)
            {
                return;
            }

            _hintLocalize.Term = term;
            _hintRoot.SetActive(true);
            if (_hintRoutine != null)
            {
                StopCoroutine(_hintRoutine);
            }
            _hintRoutine = StartCoroutine(HideHintRoutine());
        }

        // PORTED_RVA: 0x4d03e94
        public void HideHint()
        {
            if (_hintRoutine != null)
            {
                StopCoroutine(_hintRoutine);
                _hintRoutine = null;
            }

            _hintRoot.SetActive(false);
        }

        // PORTED_RVA: 0x4d03e28
        private IEnumerator HideHintRoutine()
        {
            yield return new WaitForSeconds(_hintDuration);
            _hintRoot.SetActive(false);
            _hintRoutine = null;
        }

        // PORTED_RVA: 0x4d03f04
        public CompanionHudButtonContainer()
        {
        }
    }
}
