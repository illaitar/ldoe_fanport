// PORTED_CLASS: Assets.Core.Models.BoolFlags.BoolFlag
using Assets.Core.Manager;

namespace Assets.Core.Models.BoolFlags
{
    public class BoolFlag
    {
        private bool _isActive;

        // PORTED_RVA: 0x5f38154
        // PORTED_RVA: 0x5f381f0
        public event BoolFlagHandler Changed;

        // PORTED_RVA: 0x5f383b4
        public bool IsActive => _isActive;

        // PORTED_RVA: 0x5f3828c
        public BoolFlag(bool isActive)
        {
            _isActive = isActive;
        }

        // PORTED_RVA: 0x5f382b4
        public void SetActive(bool value)
        {
            if (_isActive != value)
            {
                _isActive = value;
                CallChanged();
            }
        }

        // PORTED_RVA: 0x5f382d0
        private void CallChanged()
        {
            Changed?.Invoke();
            CryptoManager.SetDirty();
        }
    }
}
