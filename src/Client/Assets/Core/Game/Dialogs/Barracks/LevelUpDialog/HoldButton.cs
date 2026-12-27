// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.HoldButton
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks.LevelUpDialog
{
    public class HoldButton : global::UnityEngine.UI.Button
    {
        private global::Assets.Core.Manager.ModelViews.SecondsRateModelView _secondsRate;
        private bool _isPressed;
        private bool _isHold;
        private float _pressTickBeforeActivate;
        private float _pressHoldTime;
        private global::UnityEngine.UI.Button.ButtonClickedEvent _onClick = new global::UnityEngine.UI.Button.ButtonClickedEvent();
        private global::UnityEngine.UI.Button.ButtonClickedEvent _onHold = new global::UnityEngine.UI.Button.ButtonClickedEvent();
        [global::UnityEngine.SerializeField]
        private float _holdActivateAfter = 1f;
        [global::UnityEngine.SerializeField]
        private float _pressTickCountMax = 0.3f;

        public global::UnityEngine.UI.Button.ButtonClickedEvent OnClick
        {
            // PORTED_RVA: 0x52c3f6c
            get => _onClick;
            // PORTED_RVA: 0x52c3f74
            set => _onClick = value;
        }

        public global::UnityEngine.UI.Button.ButtonClickedEvent OnHold
        {
            // PORTED_RVA: 0x52c3f84
            get => _onHold;
            // PORTED_RVA: 0x52c3f8c
            set => _onHold = value;
        }

        // PORTED_RVA: 0x52c3f9c
        private void LateUpdate()
        {
            if (!IsActive() || !IsInteractable() || !_isPressed)
            {
                return;
            }
            if (_holdActivateAfter <= _pressTickBeforeActivate)
            {
                if (_pressTickCountMax <= _pressHoldTime)
                {
                    _onHold.Invoke();
                    _pressHoldTime -= _pressTickCountMax;
                }
                else
                {
                    _pressHoldTime += global::UnityEngine.Time.deltaTime;
                }
                _isHold = true;
            }
            else
            {
                _pressTickBeforeActivate += global::UnityEngine.Time.deltaTime;
            }
        }

        // PORTED_RVA: 0x52c4054
        public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            _isPressed = true;
        }

        // PORTED_RVA: 0x52c4074
        public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            Click();
            _isPressed = false;
            _isHold = false;
            _pressTickBeforeActivate = 0f;
        }

        // PORTED_RVA: 0x52c409c
        private void Click()
        {
            if (IsActive() && IsInteractable() && !_isHold)
            {
                _onClick.Invoke();
            }
        }

        // PORTED_RVA: 0x52c40f4
        private void Clear()
        {
            _isPressed = false;
            _isHold = false;
            _pressTickBeforeActivate = 0f;
        }

        // PORTED_RVA: 0x52c4100
        public void Dispose()
        {
            _isPressed = false;
            _isHold = false;
            _pressTickBeforeActivate = 0f;
        }

        // PORTED_RVA: 0x52c410c
        public HoldButton() { }
    }
}
